using HarmonyLib;
using MarsarahTweaks.Managers;
using MarsarahTweaks.Patches.Balance;
using MarsarahTweaks.Patches.Grind;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.AccessControl;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;
using static InventoryGrid;

namespace MarsarahTweaks.Patches.Features
{
	internal class ProgressionHalt
	{
		private static readonly LogManager log = new LogManager("Progression Halt", LogManager.LogLevel.Warning);

		private static readonly HashSet<string> haltedMobPrefabs = new HashSet<string>();
		private static readonly Dictionary<string, List<string>> chestResourceRestrictions = new Dictionary<string, List<string>>()
		{
			{ "Eikthyr", new List<string> { "TreasureChest_blackforest", "TreasureChest_forestcrypt", "TreasureChest_trollcave" } },
			{ "The Elder", new List<string> { "TreasureChest_swamp", "TreasureChest_sunkencrypt" } },
			{ "Bonemass", new List<string> { "TreasureChest_mountains", "TreasureChest_mountaincave" } },
			{ "Moder", new List<string> { "TreasureChest_heath", "TreasureChest_plains_stone" } },
			{ "Yagluth", new List<string> { "TreasureChest_dvergrtower", "TreasureChest_dvergrtown" } },
			{ "The Queen", new List<string> { "TreasureChest_charredfortress", "TreasureChest_ashland_stone" } },
			{ "Fader", new List<string> { "loot_deepNorth_Granary", "loot_deepNorth_TimberHall", "Morkhalla_ChestAncient", "shipwreck_vikingship_chest", "TreasureChest_deepnorth_village", "TreasureChest_memorial_buried", "TreasureChest_morkhalla" } }
		};

		// This method is used by Marsarah UI to check chest hovers
		internal static bool IsContainerSealed(Container container)
		{
			if (!ConfigManager.AutomaticProgressionHaltEnabled.Value || container == null) return false;

			string chestName = container.name;

			foreach (var restriction in chestResourceRestrictions)
			{
				if (!GlobalKeyChecker.IsBossDefeated(restriction.Key) &&
					restriction.Value.Any(rc => chestName.StartsWith(rc)))
				{
					return true;
				}
			}

			return false;
		}

		[HarmonyPatch(typeof(CharacterDrop), nameof(CharacterDrop.GenerateDropList))]
		class ProgressionHaltCharacterDrop_Patch
		{
			static bool Prefix(CharacterDrop __instance, ref List<KeyValuePair<GameObject, int>> __result)
			{
				if (!ConfigManager.AutomaticProgressionHaltEnabled.Value) return true;
				if (__instance == null) return true;

				string prefabName = __instance.gameObject.name.Replace("(Clone)", "").Trim();

				if (!haltedMobPrefabs.Contains(prefabName)) return true;

				__result = new List<KeyValuePair<GameObject, int>>();

				log.Info($"Prevented creature drops for {prefabName} because it is progression halted.");

				return false;
			}
		}

		[HarmonyPatch(typeof(FishingFloat), nameof(FishingFloat.Catch))]
		class ProgressionHaltFishing_Patch
		{
			private static readonly Dictionary<string, List<string>> fishingResourceRestrictions = new Dictionary<string, List<string>>()
			{
				{ "Eikthyr", new List<string> { "TinOre", "CopperOre", "TrollHide", "CarrotSeeds", "SurtlingCore" } },
				{ "The Elder", new List<string> { "IronOre", "Chain", "Ooze" } },
				{ "Bonemass", new List<string> { "Obsidian", "Silver", "OnionSeeds" } },
				{ "Moder", new List<string> { "BlackMetalScrap", "Barley" } },
				{ "Yagluth", new List<string> { "Softtissue", "JuteBlue", "Sap" } },
				{ "The Queen", new List<string> { "FlametalOreNew", "Grausten" } }
			};

			private static bool IsFishingResourceHalted(string prefabName, out string bossName)
			{
				bossName = null;

				if (prefabName == "Chitin")
				{
					bossName = ConfigManager.HaltOceanBehindElderEnabled.Value ? "The Elder" : "Bonemass";

					return !GlobalKeyChecker.IsBossDefeated(bossName);
				}

				foreach (var restriction in fishingResourceRestrictions)
				{
					if (restriction.Value.Contains(prefabName) && !GlobalKeyChecker.IsBossDefeated(restriction.Key))
					{
						bossName = restriction.Key;
						return true;
					}
				}

				return false;
			}

			private static List<ItemDrop.ItemData> FilterFishingBonusLoot(List<ItemDrop.ItemData> drops)
			{
				if (!ConfigManager.AutomaticProgressionHaltEnabled.Value) return drops;
				if (drops == null || drops.Count == 0) return drops;

				List<ItemDrop.ItemData> filteredDrops = new List<ItemDrop.ItemData>();

				foreach (ItemDrop.ItemData item in drops)
				{
					if (item != null && item.m_dropPrefab != null)
					{
						string prefabName = item.m_dropPrefab.name;

						if (IsFishingResourceHalted(prefabName, out string bossName))
						{
							log.Info($"Prevented fishing bonus loot {prefabName} (x{item.m_stack}) because it is progression halted behind {bossName}.");
							continue;
						}
					}

					filteredDrops.Add(item);
				}

				return filteredDrops;
			}

			static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
			{
				List<CodeInstruction> codes = instructions.ToList();

				MethodInfo getDropListItemsMethod = AccessTools.Method(typeof(DropTable), nameof(DropTable.GetDropListItems), Type.EmptyTypes);
				MethodInfo filterFishingBonusLootMethod = AccessTools.Method(typeof(ProgressionHaltFishing_Patch), nameof(FilterFishingBonusLoot));

				if (getDropListItemsMethod == null || filterFishingBonusLootMethod == null)
				{
					log.Error("Failed to resolve methods for the fishing bonus loot transpiler.");
					return codes;
				}

				List<int> matchingIndices = new List<int>();

				for (int i = 0; i < codes.Count; i++)
				{
					if (codes[i].Calls(getDropListItemsMethod))
						matchingIndices.Add(i);
				}

				if (matchingIndices.Count != 1)
				{
					log.Error($"Fishing bonus loot transpiler expected one GetDropListItems call but found {matchingIndices.Count}. Patch not applied.");
					return codes;
				}

				codes.Insert(matchingIndices[0] + 1, new CodeInstruction(OpCodes.Call, filterFishingBonusLootMethod));

				log.Info("Fishing bonus loot transpiler applied successfully.");

				return codes;
			}
		}

		[HarmonyPatch(typeof(Piece), "DropResources")]
		class ProgressionHaltPiece_Patch
		{
			// Create a dictionary to map bosses to resources that need to be prevented
			private static readonly Dictionary<string, List<string>> pieceResourceRestrictions = new Dictionary<string, List<string>>()
			{
				{ 
					"Eikthyr", new List<string> 
					{
						"piece_chair",
						"piece_chair02",
						"piece_chair03",
						"piece_table",
						"piece_table_oak",
						"piece_table_round",
						"wood_pole_log*",
						"wood_wall_log*", // wood_pole_log_4 and wood_wall_log_4x0.5 should be taken care of
						"piece_chest_barrel",
					}
				}, 
				{ 
					"The Elder", new List<string> 
					{
						"iron*",
						"dungeon_sunkencrypt_irongate*",
					} 
				},
				{ 
					"Bonemass", new List<string> 
					{
						// Nothing
					} 
				},
				{ 
					"Moder", new List<string> 
					{
						"darkwood_roof*",
						"darkwood_gate",
					} 
				},
				{ 
					"Yagluth", new List<string> 
					{
						"blackmarble*",
						"piece_dvergr*",
						"dvergrprops*",
						"dvergrtown*",
						"dverger_guardstone*",
					} 
				},
				{ 
					"The Queen", new List<string> 
					{
						"Piece_grausten*",
						"piece_grausten*",
						"Ashlands*",
						"piece_blackwood_bench*",
					} 
				},
				{ "Fader", new List<string>
					{
						// Architecture
						"stave_*",
						"scale_*",
						"piece_drawbridge",

						// Furniture, lighting and decoration
						"piece_bench_runed",
						"piece_chair_runed",
						"piece_chest_warderobe",
						"piece_hoodedlantern",
						"piece_moose_throne",
						"piece_table_runed",
						"piece_table_runed_small",
						"rug_moose",
						"rug_seal",
						"piece_icecube",
						"Morkhalla_ChestAncient",
						"Morkhalla_Stonepile",

						// Crafting stations and extensions
						"blackforge_ext5_apron",
						"cauldron_ext7_smoker",
						"piece_magetable_ext4",
						"piece_FrostFoundry",
						"piece_FrostKiln",

						// Resource stacks
						"bar_gold_stack",
						"wood_frost_stack"
					}
				}
			};

			static bool Prefix(Piece __instance)
			{
				if (ConfigManager.AutomaticProgressionHaltEnabled.Value)
				{
					if (__instance.IsPlacedByPlayer())
					{
						return true;
					}

					string prefabName = Utils.GetPrefabName(__instance.gameObject);

					foreach (var bossEntry in pieceResourceRestrictions)
					{
						string bossName = bossEntry.Key;
						List<string> restrictedPieces = bossEntry.Value;

						bool bossDefeated = GlobalKeyChecker.IsBossDefeated(bossName);

						if (!bossDefeated)
						{
							foreach (var piece in restrictedPieces)
							{
								bool matches = piece.EndsWith("*") ? prefabName.StartsWith(piece.Substring(0, piece.Length - 1), StringComparison.Ordinal) : prefabName == piece;

								if (matches)
								{
									log.Info($"Prevented Piece resource drop for {__instance.name} because {bossName} has not been defeated.");
									return false; // Prevent dropping
								}
							}
						}
					}

					return true; // Allow dropping if none of the conditions match
				}

				return true; // Default return value
			}
		}

		[HarmonyPatch(typeof(Container), "Interact")]
		static class ContainerInteract_Patch
		{
			static bool Prefix(Container __instance, Humanoid character, bool hold, bool alt, ref bool __result)
			{
				if (hold) return true; // Allow normal behavior for hold interactions ??

				if (!ConfigManager.AutomaticProgressionHaltEnabled.Value) return true; // Skip if disabled

				//string chestName = __instance.name.Replace("(Clone)", "").Trim();
				string chestName = __instance.name;
				foreach (var restriction in chestResourceRestrictions)
				{
					string bossName = restriction.Key;
					List<string> restrictedChests = restriction.Value;
					bool bossDefeated = GlobalKeyChecker.IsBossDefeated(bossName);

					//if (!bossDefeated && restrictedChests.Contains(chestName))
					if (!bossDefeated && restrictedChests.Any(rc => chestName.StartsWith(rc)))
					{
						// Prevent interaction and show message
						character.Message(MessageHud.MessageType.Center, $"This chest is magically sealed by {bossName}.");
						__result = false;
						return false;
					}
				}
				return true; // Allow normal behavior for unrestricted chests
			}
		}

		[HarmonyPatch(typeof(Container), "DropAllItems", new Type[] { })] // Patch the version without parameters (there are two overloads)
		static class ContainerDropItems_Patch
		{
			static bool Prefix(Container __instance)
			{
				if (!ConfigManager.AutomaticProgressionHaltEnabled.Value) return true; // Skip if disabled

				//string chestName = __instance.name.Replace("(Clone)", "").Trim();
				string chestName = __instance.name;
				foreach (var restriction in chestResourceRestrictions)
				{
					string bossName = restriction.Key;
					List<string> restrictedChests = restriction.Value;
					bool bossDefeated = GlobalKeyChecker.IsBossDefeated(bossName);

					//if (!bossDefeated && restrictedChests.Contains(chestName))
					if (!bossDefeated && restrictedChests.Any(rc => chestName.StartsWith(rc)))
					{
						// Prevent content drop
						log.Info($"Prevented Container content drop for {__instance.name} because {bossName} has not been defeated.");
						return false; // Skip DropAllItems
					}
				}
				return true; // Allow normal behavior for unrestricted chests
			}
		}


		[HarmonyPatch(typeof(Pickable), "Interact")]
		static class PickableInteract_Patch
		{
			private static readonly Dictionary<string, List<string>> pickableResourceRestrictions = new Dictionary<string, List<string>>()
			{
				{ "Eikthyr", new List<string> 
					{ 
						"Pickable_Carrot", 
						"Pickable_SeedCarrot",
						"Pickable_Thistle",
						//"Pickable_ForestCryptRemains01", // MC these are the bones that also spawn in the meadows too
						//"Pickable_ForestCryptRemains02", 
						//"Pickable_ForestCryptRemains03", 
						//"Pickable_ForestCryptRemains04",
						"BlueberryBush",
						"Pickable_Mushroom_yellow",
						"Pickable_SurtlingCoreStand",
						"Pickable_Tin"
					} 
				},
				{ "The Elder", new List<string> 
					{
						"Pickable_Turnip",
						"Pickable_SeedTurnip",
						"Pickable_BogIronOre", // MC: What is this?
					} 
				},
				{ "Bonemass", new List<string> 
					{
						"Pickable_DragonEgg",
						"Pickable_MountainCaveCrystal",
						"Pickable_MountainCaveObsidian",
						"Pickable_MountainRemains01_buried",
						"Pickable_Hairstrands01",
						"Pickable_Hairstrands02",
						"Pickable_MeatPile",
						"Pickable_Obsidian",
						"Pickable_Onion",
						"Pickable_SeedOnion",
						"hanging_hairstrands"
					} 
				},
				{  "Moder", new List<string>
					{
						"CloudberryBush",
						"Pickable_Barley",
						"Pickable_Barley_Wild",
						"Pickable_Flax",
						"Pickable_Flax_Wild",
						"Pickable_Tar",
						"Pickable_TarBig",
						"goblin_totempole"
					}
				},
				{ "Yagluth", new List<string> 
					{
						"Pickable_DvergerThing",
						"Pickable_DvergrLantern",
						"Pickable_DvergrMineTreasure",
						"Pickable_DvergrStein",
						"Pickable_Mushroom_JotunPuffs",
						"Pickable_Mushroom_Magecap",
						"Pickable_RoyalJelly",
						"Pickable_BlackCoreStand",
					} 
				},
				{ "The Queen", new List<string> 
					{
						"VineAsh",
						"Pickable_Ashstone",
						"Pickable_Charredskull",
						"Pickable_Fiddlehead",
						"Pickable_SmokePuff",
						"Pickable_Meteorite",
						"Pickable_MoltenCoreStand",
						"Pickable_SulfurRock",
						"Pickable_VoltureEgg",
						"Pickable_Pot_Shard",
						"Pickable_Swordpiece1",
						"Pickable_Swordpiece2",
						"Pickable_Swordpiece3",
					} 
				},
				{ "Fader", new List<string>
					{
						"LingonberryBush",
						"Pickable_Branch_Snow",
						"Pickable_Kale",
						"Pickable_SeedKale",
						"Pickable_Oat",
						"Pickable_Poteitr",
						"Pickable_Snowball",
						//"Pickable_Forestlantern", // MC: is this the lantern from the lantern alt biome?
						"Pickable_FrostCoreHanger",
						"Pickable_GlowWorm",
						"Morkhalla_Eye1",
						"Morkhalla_Eye2",
						"Morkhalla_Eye3",
						"Morkhalla_Eye4",
						"Morkhalla_Eye5_gemstone", // Ashlands gem
						"Morkhalla_Eye6_gemstone", // Ashlands gem
						"Morkhalla_Eye7_gemstone"  // Ashlands gem
					}
				}
			};

			static bool Prefix(Pickable __instance, Humanoid character, ref bool __result)
			{
				if (!ConfigManager.AutomaticProgressionHaltEnabled.Value) return true;

				// Access private fields via reflection
				FieldInfo nviewField = typeof(Pickable).GetField("m_nview", BindingFlags.NonPublic | BindingFlags.Instance);
				FieldInfo enabledField = typeof(Pickable).GetField("m_enabled", BindingFlags.NonPublic | BindingFlags.Instance);

				if (nviewField == null || enabledField == null)
				{
					log.Error("[ERROR] Could not access private fields in Pickable!");
					return true;
				}

				ZNetView nview = (ZNetView)nviewField.GetValue(__instance);
				int enabled = (int)enabledField.GetValue(__instance);

				if (!nview.IsValid() || enabled == 0)
				{
					return true;
				}

				string pickableName = __instance.name;
				//string rawName = __instance.name;
				//string pickableName = Regex.Split(rawName, @"[\s\(]")[0];
				//log.Info($"[PickupCheck] Raw Name: {rawName}, Cleaned Name: {pickableName}");

				/*ZDO zdo = nview.GetZDO();
				if (zdo != null)
				{
					//log.Info($"[PickupCheck] Prefab: {__instance.gameObject.name}, Trimmed: {pickableName}");
					log.Info($"[PickupCheck] Raw Name: {rawName}, Cleaned Name: {pickableName}");
					log.Info($"[PickupCheck] Owner: {zdo.GetOwner()}, ZDO ID: {zdo.m_uid}");
					//log.Info($"[PickupCheck] Owner: {zdo.GetOwner()}, ZDO ID: {zdo.m_uid}, Pos: {__instance.transform.position}");

					long ownerId = zdo.GetOwner();
					long localPlayerId = ZNet.instance.LocalPlayerCharacterID.UserID;

					//log.Info($"[PickupCheck] My ID: {localPlayerId}");

					// Try to find the player's name from the player list
					var playerInfo = ZNet.instance.GetPlayerList().Where(p => p.m_characterID.UserID == ownerId).Cast<ZNet.PlayerInfo?>().FirstOrDefault();

					string ownerName = playerInfo.HasValue ? playerInfo.Value.m_name : "Unknown";

					// LogInfo ownership info
					if (ownerId == localPlayerId)
					{
						log.Info($"[PickupCheck] This object belongs to me ({localPlayerId} - {ownerName})");
					}
					else if (ZNet.instance.GetServerPeer() != null && ownerId == ZNet.instance.GetServerPeer().m_uid)
					{
						log.Info($"[PickupCheck] This object belongs to the server ({ownerName})");
					}
					else
					{
						log.Info($"[PickupCheck] This object belongs to {ownerName} (ID: {ownerId})");
					}

					// LogInfo Venture's VV_LastReset info if present
					if (zdo.GetInt("VV_LastReset", -1) != -1)
					{
						int resetDay = zdo.GetInt("VV_LastReset", -1);
						log.Info($"[PickupCheck] Venture reset detected - VV_LastReset = {resetDay}");
					}
					else
					{
						log.Info($"[PickupCheck] No VV_LastReset value found (not reset by Venture?)");
					}
				}
				else
				{
					log.Info("[PickupCheck] No ZDO found for pickable.");
				}*/

				foreach (var restriction in pickableResourceRestrictions)
				{

					string bossName = restriction.Key;
					List<string> restrictedPickables = restriction.Value;

					bool bossDefeated = GlobalKeyChecker.IsBossDefeated(bossName);

					//if (!bossDefeated && restrictedPickables.Contains(pickableName))
					if (!bossDefeated && restrictedPickables.Any(rp => pickableName.StartsWith(rp)))
					{
						character.Message(MessageHud.MessageType.Center, $"{bossName} has a strong hold on this object");
						log.Info($"Halted Pickable {pickableName} for boss {bossName}");
						__result = false;
						return false;
					}
					/*else
					{
						log.Info($"Did not halt {pickableName} for boss {bossName}");
					}*/
				}

				return true; // Allow original method
			}
		}

		[HarmonyPatch(typeof(PickableItem), "Interact")]
		static class PickableItemInteract_Patch
		{
			private static readonly Dictionary<string, List<string>> pickableItemResourceRestrictions = new Dictionary<string, List<string>>()
			{
				{ "Eikthyr", new List<string> { "Pickable_ForestCryptRandom" } },
				{ "The Elder", new List<string> { "Pickable_SunkenCryptRandom" } },
				{ "Bonemass", new List<string> { "Pickable_MountainCaveRandom" } },
				{ "Fader", new List<string> { "Pickable_MorkHallaTreasure" } }
			};

			static bool Prefix(PickableItem __instance, Humanoid character, ref bool __result) // MC: Test this (was Pickable type in paramater)
			{
				if (!ConfigManager.AutomaticProgressionHaltEnabled.Value) return true;

				// Access private fields via reflection
				FieldInfo nviewField = typeof(PickableItem).GetField("m_nview", BindingFlags.NonPublic | BindingFlags.Instance);

				if (nviewField == null)
				{
					log.Error("Could not access private fields in PickableItem!");
					return true;
				}

				ZNetView nview = (ZNetView)nviewField.GetValue(__instance);

				if (!nview.IsValid())
				{
					return true;
				}

				string pickableItemName = __instance.name;
				//string pickableItemName = __instance.name.Replace("(Clone)", "").Trim();
				//string pickableItemName = Regex.Split(__instance.name, @"[\s\(]")[0];

				foreach (var restriction in pickableItemResourceRestrictions)
				{

					string bossName = restriction.Key;
					List<string> restrictedPickableItems = restriction.Value;

					bool bossDefeated = GlobalKeyChecker.IsBossDefeated(bossName);

					//if (!bossDefeated && restrictedPickableItems.Contains(pickableItemName))
					if (!bossDefeated && restrictedPickableItems.Any(rpi => pickableItemName.StartsWith(rpi)))
					{
						character.Message(MessageHud.MessageType.Center, $"{bossName} has a strong hold on this object");
						log.Info($"Halted PickableItem {pickableItemName} for boss {bossName}");
						__result = false;
						return false;
					}
				}

				return true; // Allow original method
			}
		}

		[HarmonyPatch(typeof(ZNetScene), "Update")]
		class ProgressionHalt_Patch
		{
			private static bool dropsSet = false;
			private static bool trophyDropsSet = false;
			private static bool betterDropsSet = false;

			// Backup dictionaries
			private static readonly Dictionary<string, float> mineDropBackup = new Dictionary<string, float>();
			private static readonly Dictionary<string, float> mine5DropBackup = new Dictionary<string, float>();
			private static readonly Dictionary<string, float> destroyedDropBackup = new Dictionary<string, float>();
			private static readonly Dictionary<string, GameObject> destructibleDropBackup = new Dictionary<string, GameObject>();
			//private static readonly Dictionary<string, DropTable> treeLogDropBackup = new Dictionary<string, DropTable>();
			private static readonly Dictionary<string, float> treeLogDropBackup = new Dictionary<string, float>();
			private static readonly Dictionary<string, float> treeBaseDropBackup = new Dictionary<string, float>();

			// Prefab dictionary
			private static readonly Dictionary<string, List<string>> bossPrefabHolds = new Dictionary<string, List<string>>()
			{
				{ 
					"Eikthyr", new List<string> 
					{
						"Greydwarf",
						"Greydwarf_Elite", // Drops Ancient Seeds - mandatory for Elder summon.
						"Greydwarf_Shaman",
						"Troll",
						"Bjorn",
						"Bjorn_sleeping",
						"Ghost",
						"Ghost_sleeping",
						"TentaRoot_wild",
						//"Skeleton",
						"Skeleton_Poison",
						"Pickable_Carrot",
						"Pickable_SeedCarrot",
						"BlueberryBush",
						"MineRock_Tin",
						"MineRock_Copper",
						"rock4_copper_frac",
						"Birch_log_half",
						"BirchStub",
						"Oak_log_half",
						"Pinetree_01_Stub",
						"PineTree_log_half",
						"BonePileSpawner",
						"Spawner_GreydwarfNest",
						"barrell",
						"shipwreck_karve_bottomboards",
						"shipwreck_karve_bow",
						//"shipwreck_karve_chest", // MC: this is not a DropOnDestroyed like the rest
						"shipwreck_karve_dragonhead",
						"shipwreck_karve_stern",
						"shipwreck_karve_sternpost",
						"EvilHeart_Forest", // Not normally encountered
						"EvilHeart_Swamp",  // Not normally encountered
						"prop_piece_brazierfloor01",
						"prop_piece_cauldron",
						"prop_cauldron_ext3_butchertable",
						"prop_preptable",
						"prop_piece_workbench_ext3",
						"prop_piece_workbench_ext4",
						"CastleKit_brazier",
					}
				},
				{
					"The Elder", new List<string>
					{
						"Leech",
						"Leech_cave",
						"Draugr",
						"Draugr_Ranged",
						"Draugr_Elite",
						"Draugr_sleeping",
						"Draugr_Ranged_sleeping",
						"Draugr_Elite_sleeping",
						"Surtling",
						"Blob",
						"BlobElite",
						"Wraith",
						"Writhan",
						"Abomination",
						"sapling_turnip",
						"sapling_seedturnip",
						"Pickable_Turnip",
						"Pickable_SeedTurnip",
						"MineRock_Iron",
						"dungeon_sunkencrypt_irongate_rusty",
						"mudpile_frac",
						"mudpile2_frac",
						"mudpile_beacon",
						"SwampTree1_log",
						"Spawner_DraugrPile",
						"GuckSack",
						"GuckSack_small",
						"mudpile_old", // MC: what is this?
					}
				},
				{
					"Bonemass", new List<string>
					{
						"Wolf",
						"Ulv",
						"Fenring",
						"Fenring_Cultist",
						"Hatchling",
						"StoneGolem",
						//"Serpent", // Ocean
						//"Leviathan", // Ocean
						"Pickable_MountainCaveCrystal",
						"Pickable_MountainCaveObsidian",
						//"Pickable_MeatPile",
						"Pickable_Onion",
						"Pickable_SeedOnion",
						"sapling_onion",
						"sapling_seedonion",
						"MineRock_Obsidian",
						"silvervein_frac",
						"rock3_silver_frac",
						"fenrirhide_hanging",
						"fenrirhide_hanging_door",
						"hanging_hairstrands",
						"cloth_hanging_door",
						"cloth_hanging_door_double",
						"cloth_hanging_long"
					}
				},
				{
					"Moder", new List<string>
					{
						"Goblin",
						"GoblinArcher",
						"GoblinBrute",
						"GoblinShaman",
						"Deathsquito",
						"Lox",
						"Unbjorn",
						"BlobTar",
						"CloudberryBush",
						"Pickable_Barley",
						"Pickable_Barley_Wild",
						"sapling_flax",
						"Pickable_Flax",
						"Pickable_Flax_Wild",
						"goblin_totempole",
						"prop_itemstand_TrophyGoblinShaman",
						"goblin_trashpile"
					}
				},
				{
					"Yagluth", new List<string>
					{
						"Dverger",
						"DvergerMage",
						"DvergerMageFire",
						"DvergerMageIce",
						"DvergerMageSupport",
						"Tick",
						"Seeker",
						"SeekerBrute",
						"SeekerBrood",
						"SeekerQueen",
						"Gjall",
						"Hare",
						//"Pickable_DvergerThing",
						//"Pickable_DvergrLantern",
						//"Pickable_DvergrMineTreasure",
						//"Pickable_DvergrStein",
						//"Pickable_Mushroom_JotunPuffs",
						//"Pickable_Mushroom_Magecap",
						//"Pickable_RoyalJelly",
						//"Pickable_BlackCoreStand",
						"sapling_jotunpuffs",
						"sapling_magecap",
						"giant_arm",
						"giant_brain_frac",
						"giant_helmet1_destruction",
						"giant_helmet2_destruction",
						"giant_ribs_frac",
						"giant_skull_frac",
						"giant_sword1_destruction",
						"giant_sword2_destruction",
						"yggashoot_log_half",
						"YggaShoot_small1",
						"blackmarble_post01",
						"trader_wagon_destructable",
						"blackmarble_altar_crystal"
					}
				},
				{
					"The Queen", new List<string>
					{
						"DvergerAshlands",
						"Charred_Archer",
						"Charred_Archer_Fader",
						"Charred_Melee",
						"Charred_Melee_Fader",
						"Charred_Melee_Dyrnwyn",
						"Charred_Twitcher",
						"Charred_Twitcher_Summoned",
						"Charred_Mage",
						"Morgen",
						"Morgen_NonSleeping",
						"Volture",
						"Asksvin",
						"FallenValkyrie",
						"BlobLava",
						"BonemawSerpent",
						"lavarock_ashlands1",
						//"VineAsh",
						//"Pickable_Ashstone",
						//"Pickable_Charredskull",
						//"Pickable_Fiddlehead",
						//"Pickable_Meteorite",
						//"Pickable_MoltenCoreStand",
						//"Pickable_SmokePuff",
						//"Pickable_VoltureEgg",
						"Pickable_SulfurRock",
						"FlametalRockstand",
						"FlametalRockstand_frac",
						"LeviathanLava",
						"dvergrprops_crate_ashlands",
						"AshlandsTree1",
						"AshlandsTree3",
						"AshlandsTree4",
						"AshlandsTree5",
						"AshlandsTree6",
						"AshlandsTree6_big",
						"AshlandsTreeLogHalf1",
						"AshlandsTreeLogHalf2",
						"AshlandsTreeStump1",
						"AshlandsTreeStump2",
						"AshlandsTreeStump3",
						"AshlandsBranch1",
						"AshlandsBranch2",
						"AshlandsBranch3",
						"AshlandsBush1",
						"AshlandsBush2",
						"Ashlands_rock1",
						"Ashlands_rock2",
						"MineRock_Meteorite",
						"UnstableLavaRock",
						"Spawner_CharredCross",
						"Spawner_CharredStone",
						"Spawner_CharredStone_Elite",
						"GraveStone_Broken_CharredTwitcherNest",
						"GraveStone_Broken_World",
						"GraveStone_CharredTwitcherNest",
						"GraveStone_CharredFaderLocation",
						"GraveStone_Elite_Broken_CharredTwitcherNest",
						"GraveStone_Elite_CharredTwitcherNest",
						"ashland_pot1_green",
						"ashland_pot1_red",
						"ashland_pot2_green",
						"ashland_pot2_red",
						"ashland_pot3_green",
						"ashland_pot3_red",
						"CharredBanner1",
						"CharredBanner2",
						"CharredBanner3",
						"Charred_altar_bellfragment",
						"piece_Charred_Balista",
						"Ashlands_Fortress_Floor",
						"Ashlands_Fortress_Wall_Pillar",
						"Ashlands_Fortress_Wall_Pillar_base",
						"Ashlands_Fortress_Wall_Pillar_base_frac",
						"Ashlands_Fortress_Wall_Pillar_frac",
						"Ashlands_Fortress_Wall_PillarTop",
						"Ashlands_Fortress_Wall_PillarTop_frac",
						"Ashlands_Fortress_Wall_PillarTopStone",
						"Ashlands_Fortress_Wall_PillarTopStone_frac",
						"Ashlands_Fortress_Wall_Spikes",
						"Ashlands_Ruins_Floor_1point5x1point5",
						"Ashlands_Ruins_Floor_1point5x1point5_broken",
						"Ashlands_Ruins_Floor_3x3",
						"Ashlands_Ruins_Floor_3x3_broken1",
						"Ashlands_Ruins_Floor_3x3_broken2",
						"Ashlands_Ruins_Floor_3x3_broken3",
						"Ashlands_Ruins_Floor_6x6",
						"Ashlands_Ruins_Floor_6x6_broken1",
						"Ashlands_Ruins_Floor_6x6_broken2",
						"Ashlands_Ruins_Ramp",
						"Ashlands_Ruins_Ramp_Upsidedown",
						"Ashlands_Ruins_TopStone",
						"Ashlands_Ruins_twist_ArchBig",
						"Ashlands_Ruins_twist_PillarBase",
						"Ashlands_Ruins_twist_PillarBaseSmall",
						"Ashlands_Ruins_Wall_4x6",
						"Ashlands_Ruins_Wall_Windows_Broken_4x6",
						"Ashland_Stair",
						"Ashland_Steepstair",
						"Ashlands_Altar",
						"Ashlands_Arch2_Broken1",
						"Ashlands_Arch2_Broken2",
						"Ashlands_ArchRoof",
						"Ashlands_ArchRoofDamaged",
						"Ashlands_ArchRoofDamaged_half1",
						"Ashlands_ArchRoofDamaged_half2",
						"Ashlands_ArchRoofLong_Damaged",
						"Ashlands_Boss_Pillar",
						"Ashlands_Boss_Pillar_Twist_broken1",
						"Ashlands_Boss_Pillar_Twist_broken2",
						"Ashlands_Boss_Pillar_Twist_broken3",
						"Ashlands_Floor",
						"Ashlands_floor_large",
						"Ashlands_floor_large_fractured",
						"Ashlands_Pillar4",
						"Ashlands_Pillar4_tip_broken1",
						"Ashlands_Pillar4_tip_broken2",
						"Ashlands_Pillar4_tip2_broken1",
						"Ashlands_Pillar4_tip2_broken2",
						"Ashlands_Pillar4_tip3_broken1",
						"Ashlands_Pillar4_tip3_broken2",
						"Ashlands_Pillar4_tip3_broken3",
						"Ashlands_PillarBase3_double",
						"Ashlands_WallBlock",
						"rock4_ashlands_frac",
						"cliff_ashlands_Arch_frac",
						"cliff_ashlands1_frac",
						"cliff_ashlands2_frac",
						"cliff_ashlands4_frac",
						"cliff_ashlands6_frac",
						"cliff_ashlands7_HalfArch_frac",
						"cliff_ashlandsflowrock_frac",
						"asksvin_carrion",
						"asksvin_carrion2",
						"morgenhole_pile",
						// These are not halted but don't know if they are the ones that drop things
						//"Ashlands_Arch1",
						//"Ashlands_Arch2",
						//"Ashlands_Pillar4_tip",
						//"Ashlands_Pillar4_tip2",
						//"Ashlands_Pillar4_tip3",
						//"Ashlands_Ramp",
						//"Ashlands_Ruins_Wall_Broken3_4x6",
						//"Ashlands_Ruins_Wall_Broken4_4x6",
						//"Ashlands_Ruins_Wall_Broken5_4x6",
						//"Ashlands_Ruins_Wall_Top_wHole",
						//"Ashlands_Ruins_Wall_Window_4x6_broken2",
						//"Ashlands_Ruins_Wall_Window_4x6_broken3",
						//"Ashlands_Ruins_Wall_Window_4x6_broken4",
						//"Ashlands_Ruins_Wall_Window_4x6_broken5",
						//"Ashlands_Ruins_Wall_Window_4x6_broken6",
						//"Ashlands_StairsBroad",
						//"Ashlands_Wall_2x2",
						//"Ashlands_Wall_2x2_cornerL",
						//"Ashlands_Wall_2x2_cornerL_top",
						//"Ashlands_Wall_2x2_cornerR",
						//"Ashlands_Wall_2x2_cornerR_top",
						//"Ashlands_Wall_2x2_edge",
						//"Ashlands_Wall_2x2_edge_top",
						//"Ashlands_Wall_2x2_edge2",
						//"Ashlands_Wall_2x2_edge2_top",
						//"Ashlands_Wall_2x2_top",
						//"Ashlands_WallBlock_1x2x2",
						//"Ashlands_WallBlock_base",
						"prop_cauldron_ext6_rollingpins",
						"Spawner_CharredStone_event",
						"veg_skull_Ashlands"
					}
				},
				{
					"Fader", new List<string>
					{
						"Barka",
						"BlobMork",
						"BlobMorkMini",
						"BlobMorkBig", // Hexahedric Pulp
						"DvergerDeepNorth",
						"Elaking",
						"ElakingLantern",
						"ElakingMole",
						"FallenWarrior",
						"Frysling", // Frozen surtling???? - drops frost core
						"GoblinDeepNorth",
						"Greydwarf_Frozen",
						"Greydwarf_Shaman_Frozen",
						"JotunWarrior",
						"JotunWarriorDualWield",
						"JotunWitch",
						"Moose",
						"Seal",
						"Seal_Pup",
						"Skeleton_DeepNorth",
						// Mining resources
						"goldvein_frac",
						"TrollFrost_Frac",
						"TrollFrost_Frac_arm",
						"TrollFrost_Frac_legs",
						"IcePond_rock_frac",
						"IceShore",
						"IceShore_frac",
						"ShimmeringSand_rock_frac",
						"StumpHut_frac",
						// Trees
						"FirTree_big",
						"SnowFirTree",
						"SnowFirTree 2",
						"Pinetree_Snow",
						"Pinetree_Snow_dead",
						// Stumps
						"FirTree_Big_plantable_Stub",
						"FirTree_Snow_Stub",
						"Pinetree_Snow_Stub",
						// Half logs
						"FirTree_big_log_half",
						"FirTree_Snow_log_half",
						"PineTree_Snow_log_half",
						"PineTree_Snow_log_XL_half",
						"PineTree_Snow_log_half_frost_troll",
						// Small trees and tree remnants
						"SnowFirTree_small",
						"StumpLog",
						"stubbe_deepnorth",
						"StumpHole",
						// Environmental destructibles
						"BlackIceShard_01",
						"BlackIceShard_02",
						"BlackIce_Core",
						"FirTree_oldLog_deepnorth",
						"HoleRock_root1",
						"HoleRock_rootBush1",
						"HoleRock_rootFloor1",
						"HoleRock_rootWall1",
						"IceShard_01",
						"IceShard_02",
						"IceShard_03",
						"IceShard_04",
						"IceShard_05",
						"IceShard_06",
						"ice1",
						// Morkhalla destructibles
						"Morkhalla_Bedroll1",
						"Morkhalla_Bedroll2",
						"Morkhalla_Bench",
						"Morkhalla_Stool",
						"Morkhalla_Table",
						"Morkhalla_Trainingdummy1",
						"Morkhalla_Trainingdummy2",
						"Morkhalla_WeaponStand",
						"Morkhalla_coal_pile_memorial",
						"Morkhalla_firepit",
						"Morkhalla_Rubble1",
						"Morkhalla_Rubble2",
						"Morkhalla_Rubble3",
						"Morkhalla_Rubble4",
						"Morkhalla_Banner1",
						"Morkhalla_Banner2",
						"Morkhalla_Rug_corner",
						"Morkhalla_Rug_end1",
						"Morkhalla_Rug_end2",
						"Morkhalla_Rug_middle",
						"Morkhalla_Rug_stair",
						"Morkhalla_rubble_trashpile",
						// Village props
						"prop_chest_warderobe",
						"prop_piece_bench_runed",
						"PropFeastDeepNorth",
						// Lanterns (alt biome?)
						//"Pickable_Forestlantern",
						//"deepnorth_lantern_standing",
						// Elaking destructibles
						"elaking_trashpile",
						"Spawner_Hole",
						"Spawner_Hole_double",
						// Frozen creatures
						"FrozenGD",
						"FrozenSkeleton_Pose1",
						"FrozenSkeleton_Pose2",
					}
				}
			};
			private static readonly List<string> oceanPrefabs = new List<string>()
			{
				"Serpent",
				"Leviathan"
			};

			// Tracking last defeated states to determine when changes occur
			private static bool lastEikthyrDefeated = GlobalKeyChecker.IsBossDefeated("Eikthyr");
			private static bool lastElderDefeated = GlobalKeyChecker.IsBossDefeated("The Elder");
			private static bool lastBonemassDefeated = GlobalKeyChecker.IsBossDefeated("Bonemass");
			private static bool lastModerDefeated = GlobalKeyChecker.IsBossDefeated("Moder");
			private static bool lastYagluthDefeated = GlobalKeyChecker.IsBossDefeated("Yagluth");
			private static bool lastQueenDefeated = GlobalKeyChecker.IsBossDefeated("The Queen");
			private static bool lastFaderDefeated = GlobalKeyChecker.IsBossDefeated("Fader");

			private static bool lastProgressionHaltState = ConfigManager.AutomaticProgressionHaltEnabled.Value;
			private static bool lastOceanElderProgressionHaltState = ConfigManager.HaltOceanBehindElderEnabled.Value;
			private static bool lastTrophyDropsState = ConfigManager.BetterTrophyDropsEnabled.Value;
			private static bool lastBetterDropsState = ConfigManager.BetterDropsEnabled.Value;

			static void Postfix(ref ZNetScene __instance)
			{
				if (__instance == null) return;

				//TrophyDropsChanges.LogTrophies(__instance);

				bool bossStateChanged = false;

				if (GlobalKeyChecker.EikthyrDefeated != lastEikthyrDefeated)
				{
					lastEikthyrDefeated = GlobalKeyChecker.EikthyrDefeated;
					bossStateChanged = true;
				}
				if (GlobalKeyChecker.ElderDefeated != lastElderDefeated)
				{
					lastElderDefeated = GlobalKeyChecker.ElderDefeated;
					bossStateChanged = true;
				}
				if (GlobalKeyChecker.BonemassDefeated != lastBonemassDefeated)
				{
					lastBonemassDefeated = GlobalKeyChecker.BonemassDefeated;
					bossStateChanged = true;
				}
				if (GlobalKeyChecker.ModerDefeated != lastModerDefeated)
				{
					lastModerDefeated = GlobalKeyChecker.ModerDefeated;
					bossStateChanged = true;
				}
				if (GlobalKeyChecker.YagluthDefeated != lastYagluthDefeated)
				{
					lastYagluthDefeated = GlobalKeyChecker.YagluthDefeated;
					bossStateChanged = true;
				}
				if (GlobalKeyChecker.QueenDefeated != lastQueenDefeated)
				{
					lastQueenDefeated = GlobalKeyChecker.QueenDefeated;
					bossStateChanged = true;
				}
				if (GlobalKeyChecker.FaderDefeated != lastFaderDefeated)
				{
					lastFaderDefeated = GlobalKeyChecker.FaderDefeated;
					bossStateChanged = true;
				}

				// Check if Progression Halt was toggled
				bool progressionHaltNowEnabled = ConfigManager.AutomaticProgressionHaltEnabled.Value;
				bool oceanElderProgressionHaltNowEnabled = ConfigManager.HaltOceanBehindElderEnabled.Value;
				bool trophyDropsNowEnabled = ConfigManager.BetterTrophyDropsEnabled.Value;
				bool betterDropsNowEnabled = ConfigManager.BetterDropsEnabled.Value;

				if (progressionHaltNowEnabled != lastProgressionHaltState)
				{
					lastProgressionHaltState = progressionHaltNowEnabled;

					if (progressionHaltNowEnabled)
					{
						// Handle case Trophy/Better Drops ON and Progression Halt toggled from OFF to ON
						// Restore Trophy/Better Drops and then apply Progression Halt
						if (trophyDropsNowEnabled)
						{
							log.Info($"Restoring Trophy Drops Special");
							TrophyDropsChanges.RestoreTrophyDrops(__instance);
						}

						if (betterDropsNowEnabled)
						{
							log.Info($"Restoring Bettter Drops Special");
							BetterDropsChanges.RestoreBetterDrops(__instance);
						}

						// If Progression Halt was turned ON mid-game, run it without checking boss states or drops set
						log.Info($"Setting up Progression Halt due to re-enabling");
						HandleProgressionHalt(__instance);
						dropsSet = true;
					}
					else
					{
						// If Progression Halt was turned OFF mid-game, restore original drops
						log.Info($"Restoring Progression Halt to default entirely");
						RestoreProgressionHalt(__instance);

						// Run Trophy/Better Drops here
						log.Info($"Setting up Trophy Drops due to Progression Halt being off");
						TrophyDropsChanges.UpdateTrophyDrops(__instance);

						log.Info($"Setting up Better Drops due to Progression Halt being off");
						BetterDropsChanges.UpdateBetterDrops(__instance);
					}
				}

				if (oceanElderProgressionHaltNowEnabled != lastOceanElderProgressionHaltState)
				{
					lastOceanElderProgressionHaltState = oceanElderProgressionHaltNowEnabled;

					if (progressionHaltNowEnabled)
					{
						// Re-run the progression halt handler to apply updated ocean boss logic
						log.Info("Ocean Progression Halt setting toggled, reapplying drops.");
						HandleProgressionHalt(__instance);
						dropsSet = true;
					}
				}

				// Progression Halt logic (only if enabled)
				if (progressionHaltNowEnabled)
				{
					if (!dropsSet || bossStateChanged)
					{
						log.Info($"Setting up Progression Halt standard way");
						HandleProgressionHalt(__instance);
						dropsSet = true;
					}
				}

				// Check if Trophy Drops was toggled
				if (trophyDropsNowEnabled != lastTrophyDropsState)
				{
					lastTrophyDropsState = trophyDropsNowEnabled;

					// If Trophy Drops was toggled mid-game, run it without checking Progression Halt state (since it checks inside) or trophyDropsSet
					// This needs to be ran regardless if it's on or off
					log.Info($"Setting up Trophy Drops due to toggling");
					TrophyDropsChanges.UpdateTrophyDrops(__instance);
				}

				// Check if Better Drops was toggled
				if (betterDropsNowEnabled != lastBetterDropsState)
				{
					lastBetterDropsState = betterDropsNowEnabled;

					// If Better Drops was toggled mid-game, run it without checking Progression Halt state (since it checks inside) or trophyDropsSet
					// This needs to be ran regardless if it's on or off
					log.Info($"Setting up Better Drops due to toggling");
					BetterDropsChanges.UpdateBetterDrops(__instance);
				}

				// Trophy Drops logic (ONLY run once on game start OR when Progression Halt is enabled and bosses change)
				if (!trophyDropsSet || (progressionHaltNowEnabled && bossStateChanged))
				{
					log.Info($"Setting up Trophy Drops standard way");
					TrophyDropsChanges.UpdateTrophyDrops(__instance);
					trophyDropsSet = true;
				}

				// Better Drops logic (ONLY run once on game start OR when Progression Halt is enabled and bosses change)
				if (!betterDropsSet || (progressionHaltNowEnabled && bossStateChanged))
				{
					log.Info($"Setting up Better Drops standard way");
					BetterDropsChanges.UpdateBetterDrops(__instance);
					betterDropsSet = true;
				}
			}

			// =======================================================================
			// Progression Halt patch handler
			private static void HandleProgressionHalt(ZNetScene instance)
			{
				if (!GlobalKeyChecker.EikthyrDefeated)
				{
					HaltDropsForBoss(instance, "Eikthyr");
				}
				else
				{
					RestoreDropsForBoss(instance, "Eikthyr");
				}

				if (!GlobalKeyChecker.ElderDefeated)
				{
					HaltDropsForBoss(instance, "The Elder");
				}
				else
				{
					RestoreDropsForBoss(instance, "The Elder");
				}

				if (!GlobalKeyChecker.BonemassDefeated)
				{
					HaltDropsForBoss(instance, "Bonemass");
					HaltDrops("MountainKit");
					HaltDrops("mountainkit");
				}
				else
				{
					RestoreDropsForBoss(instance, "Bonemass");
					RestoreDrops("MountainKit");
					RestoreDrops("mountainkit");
				}

				if (!GlobalKeyChecker.ModerDefeated)
				{
					HaltDropsForBoss(instance, "Moder");
				}
				else
				{
					RestoreDropsForBoss(instance, "Moder");
				}

				if (!GlobalKeyChecker.YagluthDefeated)
				{
					HaltDropsForBoss(instance, "Yagluth");
					HaltDrops("dvergrprops");
					HaltDrops("dvergrtown");
				}
				else
				{
					RestoreDropsForBoss(instance, "Yagluth");
					RestoreDrops("dvergrprops");
					RestoreDrops("dvergrtown");
				}

				if (!GlobalKeyChecker.QueenDefeated)
				{
					HaltDropsForBoss(instance, "The Queen");
				}
				else
				{
					RestoreDropsForBoss(instance, "The Queen");
				}

				if (!GlobalKeyChecker.FaderDefeated)
				{
					HaltDropsForBoss(instance, "Fader");
				}
				else
				{
					RestoreDropsForBoss(instance, "Fader");
				}

				if (!GlobalKeyChecker.ElderDefeated && ConfigManager.HaltOceanBehindElderEnabled.Value)
				{
					HaltOceanPrefabs(instance);
				}
				else if (!GlobalKeyChecker.BonemassDefeated && !ConfigManager.HaltOceanBehindElderEnabled.Value)
				{
					HaltOceanPrefabs(instance);
				}
				else
				{
					RestoreOceanPrefabs(instance);
				}

			}

			// Restore all Progression Halt data
			private static void  RestoreProgressionHalt(ZNetScene instance)
			{
				RestoreDropsForBoss(instance, "Eikthyr");
				RestoreDropsForBoss(instance, "The Elder");
				RestoreDropsForBoss(instance, "Bonemass");
				RestoreDrops("MountainKit");
				RestoreDrops("mountainkit");
				RestoreDropsForBoss(instance, "Moder");
				RestoreDropsForBoss(instance, "Yagluth");
				RestoreDrops("dvergrprops");
				RestoreDrops("dvergrtown");
				RestoreDropsForBoss(instance, "The Queen");
				RestoreDropsForBoss(instance, "Fader");
				RestoreOceanPrefabs(instance);
			}

			// Main Halt Drops for Boss
			private static void HaltDropsForBoss(ZNetScene instance, string bossName)
			{
				if (bossPrefabHolds.TryGetValue(bossName, out List<string> prefabStrings))
				{
					foreach (string prefabString in prefabStrings)
					{
						HaltDrops(instance.GetPrefab(prefabString));
					}
				}
			}

			// Halt Ocean prefabs
			private static void HaltOceanPrefabs(ZNetScene instance)
			{
				foreach (string prefab in oceanPrefabs)
				{
					HaltDrops(instance.GetPrefab(prefab));
				}
			}

			// Overloaded HaltDrops method to handle string-based StartsWith
			private static void HaltDrops(string prefabPrefix)
			{
				foreach (GameObject prefab in ZNetScene.instance.m_prefabs)
				{
					if (prefab.name.StartsWith(prefabPrefix) && prefab.name != "dvergrprops_crate_ashlands")
					{
						HaltDrops(prefab); // Call the regular HaltDrops with the GameObject
					}
				}
			}

			// HaltDrops main handler
			private static void HaltDrops(GameObject prefab)
			{
				if (prefab == null)
				{
					log.Warn("Could not get prefab to halt drops");
					return;
				}

				// Dictionary mapping component types to their respective handlers
				Dictionary<Type, Func<GameObject, bool>> dropHandlers = new Dictionary<Type, Func<GameObject, bool>>()
				{
					{ typeof(CharacterDrop), HaltDropsMob },
					{ typeof(MineRock), HaltDropsMine },
					{ typeof(MineRock5), HaltDropsMine5 },
					{ typeof(DropOnDestroyed), HaltDropsOnDestroyed },
					{ typeof(Destructible), HaltDropsDestructible },
					{ typeof(TreeLog), HaltDropsTreeLog },
					{ typeof(TreeBase), HaltDropsTreeBase }
				};

				bool modified = false; // Track if any drop was halted

				// Iterate through all handlers and apply every matching one
				foreach (var handler in dropHandlers)
				{
					if (prefab.GetComponent(handler.Key) != null)
					{
						//handler.Value(prefab);
						if (handler.Value(prefab))
						{
							//log.Info($"Halted drop for {prefab.name} as component {handler.Key}");
							log.Info($"Halted drops for {prefab.name} via {handler.Key.Name}");
							modified = true; // Mark that at least one modification was made
						}
					}
				}

				// LogInfo components if no drop handler was triggered
				if (!modified)
				{
					log.Info("The following prefabs were not halted");
					Component[] prefabComponents = prefab.GetComponents<Component>();
					foreach (Component comp in prefabComponents)
					{
						log.Info(prefab.name + " - " + comp.ToString());
					}
				}
			}

			// Halt Drops X
			private static bool HaltDropsMob(GameObject prefab)
			{
				CharacterDrop characterDrop = prefab.GetComponent<CharacterDrop>();
				if (characterDrop == null) return false;

				string prefabName = prefab.name;

				haltedMobPrefabs.Add(prefabName);

				log.Info($"Halting creature drops for {prefabName}");

				return true;
			}

			private static bool HaltDropsMine(GameObject prefab)
			{
				MineRock prefabComponent = prefab.GetComponent<MineRock>();
				if (prefabComponent != null)
				{
					string prefabName = prefab.name;
					if (!mineDropBackup.ContainsKey(prefabName))
					{
						log.Info($"Backing up {prefabName}");
						mineDropBackup[prefabName] = prefabComponent.m_dropItems.m_dropChance;
					}
					prefabComponent.m_dropItems.m_dropChance = 0;
					return true;
				}
				return false;
			}

			private static bool HaltDropsMine5(GameObject prefab)
			{
				MineRock5 prefabComponent = prefab.GetComponent<MineRock5>();
				if (prefabComponent != null)
				{
					string prefabName = prefab.name;
					if (!mine5DropBackup.ContainsKey(prefabName))
					{
						log.Info($"Backing up {prefabName}");
						mine5DropBackup[prefabName] = prefabComponent.m_dropItems.m_dropChance;
					}
					prefabComponent.m_dropItems.m_dropChance = 0;
					return true;
				}
				return false;
			}

			private static bool HaltDropsOnDestroyed(GameObject prefab)
			{
				DropOnDestroyed prefabComponent = prefab.GetComponent<DropOnDestroyed>();
				if (prefabComponent != null)
				{
					string prefabName = prefab.name;
					if (!destroyedDropBackup.ContainsKey(prefabName))
					{
						log.Info($"Backing up {prefabName}");
						destroyedDropBackup[prefabName] = prefabComponent.m_dropWhenDestroyed.m_dropChance;
					}
					prefabComponent.m_dropWhenDestroyed.m_dropChance = 0;
					return true;
				}
				return false;
			}

			private static bool HaltDropsDestructible(GameObject prefab)
			{
				Destructible prefabComponent = prefab.GetComponent<Destructible>();
				if (prefabComponent != null)
				{
					string prefabName = prefab.name;
					if (!destructibleDropBackup.ContainsKey(prefabName))
					{
						log.Info($"Backing up {prefabName}");
						destructibleDropBackup[prefabName] = prefabComponent.m_spawnWhenDestroyed;
					}
					prefabComponent.m_spawnWhenDestroyed = null;
					return true;
				}
				return false;
			}

			/*private static bool HaltDropsTreeLog(GameObject prefab)
			{
				TreeLog prefabComponent = prefab.GetComponent<TreeLog>();
				if (prefabComponent != null)
				{
					string prefabName = prefab.name;
					if (!treeLogDropBackup.ContainsKey(prefabName))
					{
						log.Info($"Backing up {prefabName}");
						treeLogDropBackup[prefabName] = prefabComponent.m_dropWhenDestroyed;
					}
					prefabComponent.m_dropWhenDestroyed = null;
					return true;
				}
				return false;
			}*/
			private static bool HaltDropsTreeLog(GameObject prefab)
			{
				TreeLog prefabComponent = prefab.GetComponent<TreeLog>();
				if (prefabComponent != null && prefabComponent.m_dropWhenDestroyed != null)
				{
					string prefabName = prefab.name;
					if (!treeLogDropBackup.ContainsKey(prefabName))
					{
						log.Info($"Backing up {prefabName}");
						treeLogDropBackup[prefabName] = prefabComponent.m_dropWhenDestroyed.m_dropChance;
					}

					prefabComponent.m_dropWhenDestroyed.m_dropChance = 0f;
					return true;
				}
				return false;
			}

			private static bool HaltDropsTreeBase(GameObject prefab)
			{
				TreeBase prefabComponent = prefab.GetComponent<TreeBase>();
				if (prefabComponent != null && prefabComponent.m_dropWhenDestroyed != null)
				{
					string prefabName = prefab.name;
					if (!treeBaseDropBackup.ContainsKey(prefabName))
					{
						log.Info($"Backing up {prefabName}");
						treeBaseDropBackup[prefabName] = prefabComponent.m_dropWhenDestroyed.m_dropChance;
					}

					prefabComponent.m_dropWhenDestroyed.m_dropChance = 0f;
					return true;
				}
				return false;
			}

			// =======================================================================
			// Main Restore Drops for Boss
			private static void RestoreDropsForBoss(ZNetScene instance, string bossName)
			{
				if (bossPrefabHolds.TryGetValue(bossName, out List<string> prefabStrings))
				{
					foreach (string prefabString in prefabStrings)
					{
						RestoreDrops(instance.GetPrefab(prefabString));
					}
				}
			}

			// Restore Ocean Prefabs
			private static void RestoreOceanPrefabs(ZNetScene instance)
			{
				foreach (string prefab in oceanPrefabs)
				{
					RestoreDrops(instance.GetPrefab(prefab));
				}
			}

			// Overloaded RestoreDrops method to handle string-based StartsWith
			private static void RestoreDrops(string prefabPrefix)
			{
				foreach (GameObject prefab in ZNetScene.instance.m_prefabs)
				{
					if (prefab.name.StartsWith(prefabPrefix) && prefab.name != "dvergrprops_crate_ashlands")
					{
						RestoreDrops(prefab); // Call the regular RestoreDrops with the GameObject
					}
				}
			}

			// RestoreDrops main handler
			private static void RestoreDrops(GameObject prefab)
			{
				if (prefab == null)
				{
					log.Warn("Could not get prefab to restore drops");
					return;
				}

				// Dictionary mapping component types to their respective restore handlers
				Dictionary<Type, Func<GameObject, bool>> dropHandlers = new Dictionary<Type, Func<GameObject, bool>>()
				{
					{ typeof(CharacterDrop), RestoreDropsMob },
					{ typeof(MineRock), RestoreDropsMine },
					{ typeof(MineRock5), RestoreDropsMine5 },
					{ typeof(DropOnDestroyed), RestoreDropsOnDestroyed },
					{ typeof(Destructible), RestoreDropsDestructible },
					{ typeof(TreeLog), RestoreDropsTreeLog },
					{ typeof(TreeBase), RestoreDropsTreeBase }
				};

				// Iterate through all handlers and apply every matching one
				foreach (var handler in dropHandlers)
				{
					if (prefab.GetComponent(handler.Key) != null)
					{
						handler.Value(prefab);
					}
				}
			}

			// Restore Drops X
			private static bool RestoreDropsMob(GameObject prefab)
			{
				CharacterDrop characterDrop = prefab.GetComponent<CharacterDrop>();
				if (characterDrop == null) return false;

				string prefabName = prefab.name;

				if (haltedMobPrefabs.Remove(prefabName))
				{
					log.Info($"Restoring creature drops for {prefabName}");
					return true;
				}

				return false;
			}

			private static bool RestoreDropsMine(GameObject prefab)
			{
				MineRock prefabComponent = prefab.GetComponent<MineRock>();
				if (prefabComponent != null)
				{
					string prefabName = prefab.name;
					if (mineDropBackup.TryGetValue(prefabName, out var originalChance))
					{
						log.Info($"Restoring backup for {prefabName}");
						prefabComponent.m_dropItems.m_dropChance = originalChance;

						mineDropBackup.Remove(prefabName);
						return true;
					}
				}
				return false;
			}

			private static bool RestoreDropsMine5(GameObject prefab)
			{
				MineRock5 prefabComponent = prefab.GetComponent<MineRock5>();
				if (prefabComponent != null)
				{
					string prefabName = prefab.name;
					if (mine5DropBackup.TryGetValue(prefabName, out var originalChance))
					{
						log.Info($"Restoring backup for {prefabName}");
						prefabComponent.m_dropItems.m_dropChance = originalChance;

						mine5DropBackup.Remove(prefabName);
						return true;
					}
				}
				return false;
			}

			private static bool RestoreDropsOnDestroyed(GameObject prefab)
			{
				DropOnDestroyed prefabComponent = prefab.GetComponent<DropOnDestroyed>();
				if (prefabComponent != null)
				{
					string prefabName = prefab.name;
					if (destroyedDropBackup.TryGetValue(prefabName, out var originalChance))
					{
						log.Info($"Restoring backup for {prefabName}");
						prefabComponent.m_dropWhenDestroyed.m_dropChance = originalChance;

						destroyedDropBackup.Remove(prefabName);
						return true;
					}
				}
				return false;
			}

			private static bool RestoreDropsDestructible(GameObject prefab)
			{
				Destructible prefabComponent = prefab.GetComponent<Destructible>();
				if (prefabComponent != null)
				{
					string prefabName = prefab.name;
					if (destructibleDropBackup.TryGetValue(prefabName, out var originalSpawn))
					{
						log.Info($"Restoring backup for {prefabName}");
						prefabComponent.m_spawnWhenDestroyed = originalSpawn;

						destructibleDropBackup.Remove(prefabName);
						return true;
					}
				}
				return false;
			}

			/*private static bool RestoreDropsTreeLog(GameObject prefab)
			{
				TreeLog prefabComponent = prefab.GetComponent<TreeLog>();
				if (prefabComponent != null)
				{
					string prefabName = prefab.name;
					if (treeLogDropBackup.TryGetValue(prefabName, out var originalDrop))
					{
						log.Info($"Restoring backup for {prefabName}");
						prefabComponent.m_dropWhenDestroyed = originalDrop;

						treeLogDropBackup.Remove(prefabName);
						return true;
					}
				}
				return false;
			}*/

			private static bool RestoreDropsTreeLog(GameObject prefab)
			{
				TreeLog prefabComponent = prefab.GetComponent<TreeLog>();
				if (prefabComponent != null && prefabComponent.m_dropWhenDestroyed != null)
				{
					string prefabName = prefab.name;
					if (treeLogDropBackup.TryGetValue(prefabName, out float originalChance))
					{
						log.Info($"Restoring backup for {prefabName}");
						prefabComponent.m_dropWhenDestroyed.m_dropChance = originalChance;

						treeLogDropBackup.Remove(prefabName);
						return true;
					}
				}
				return false;
			}

			private static bool RestoreDropsTreeBase(GameObject prefab)
			{
				TreeBase prefabComponent = prefab.GetComponent<TreeBase>();
				if (prefabComponent != null && prefabComponent.m_dropWhenDestroyed != null)
				{
					string prefabName = prefab.name;
					if (treeBaseDropBackup.TryGetValue(prefabName, out float originalChance))
					{
						log.Info($"Restoring backup for {prefabName}");
						prefabComponent.m_dropWhenDestroyed.m_dropChance = originalChance;

						treeBaseDropBackup.Remove(prefabName);
						return true;
					}
				}
				return false;
			}
		}
	}
}
