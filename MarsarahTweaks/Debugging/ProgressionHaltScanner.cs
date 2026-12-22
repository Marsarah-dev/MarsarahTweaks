
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using HarmonyLib;
//using MarsarahTweaks.Managers;
//using UnityEngine;

//namespace MarsarahTweaks.Debugging
//{
//	internal class ProgressionHaltScanner
//	{
//		private static readonly LogManager log = new LogManager("Progression Halt Scanner", LogManager.LogLevel.Info);

//		private const bool ScanCreatureDropsEnabled = false;
//		private const bool ScanPickablesEnabled = false;
//		private const bool ScanPickableItemsEnabled = false;
//		private const bool ScanMiningResourcesEnabled = false;
//		private const bool ScanTreesAndLogsEnabled = false;
//		private const bool ScanContainersEnabled = false;
//		private const bool ScanConstructionPiecesEnabled = false;
//		private const bool ScanDestructiblesEnabled = false;
//		private const bool ScanFishingBonusLootEnabled = false;

//		[HarmonyPatch(typeof(ZNetScene), "Awake")]
//		private static class ZNetScene_Awake_Patch
//		{
//			private static void Postfix(ZNetScene __instance)
//			{
//				if (__instance == null) return;

//				try
//				{
//					if (ScanCreatureDropsEnabled)
//						ScanCreatureDrops(__instance);

//					if (ScanPickablesEnabled)
//						ScanPickables(__instance);

//					if (ScanPickableItemsEnabled)
//						ScanPickableItems(__instance);

//					if (ScanMiningResourcesEnabled)
//						ScanMiningResources(__instance);

//					if (ScanTreesAndLogsEnabled)
//						ScanTreesAndLogs(__instance);

//					if (ScanContainersEnabled)
//						ScanContainers(__instance);

//					if (ScanConstructionPiecesEnabled)
//						ScanConstructionPieces(__instance);

//					if (ScanDestructiblesEnabled)
//						ScanDestructibles(__instance);

//					if (ScanFishingBonusLootEnabled)
//						ScanFishingBonusLoot(__instance);
//				}
//				catch (Exception ex)
//				{
//					log.Error($"Progression Halt Scanner failed: {ex}");
//				}
//			}
//		}

//		// =======================================================================
//		// Creature drops
//		// =======================================================================

//		private static void ScanCreatureDrops(ZNetScene instance)
//		{
//			log.Info("=== CREATURE DROP SCANNER START ===", header: true);

//			log.Info($"Automatic Progression Halt: {ConfigManager.AutomaticProgressionHaltEnabled.Value}");
//			log.Info($"Better Creature Drops: {ConfigManager.BetterDropsEnabled.Value}");
//			log.Info($"Better Trophy Drop Rates: {ConfigManager.BetterTrophyDropsEnabled.Value}");

//			if (ConfigManager.AutomaticProgressionHaltEnabled.Value ||
//				ConfigManager.BetterDropsEnabled.Value ||
//				ConfigManager.BetterTrophyDropsEnabled.Value)
//			{
//				log.Warn("One or more progression or drop modification configs are enabled.");
//			}

//			int creatureCount = 0;
//			int dropCount = 0;
//			int emptyDropTableCount = 0;
//			int errorCount = 0;

//			HashSet<GameObject> prefabs = new HashSet<GameObject>();

//			foreach (GameObject prefab in instance.m_prefabs)
//			{
//				if (prefab != null)
//					prefabs.Add(prefab);
//			}

//			foreach (GameObject prefab in instance.m_nonNetViewPrefabs)
//			{
//				if (prefab != null)
//					prefabs.Add(prefab);
//			}

//			foreach (GameObject prefab in prefabs.OrderBy(x => x.name, StringComparer.Ordinal))
//			{
//				CharacterDrop characterDrop = prefab.GetComponent<CharacterDrop>();
//				if (characterDrop == null) continue;

//				creatureCount++;

//				try
//				{
//					Character character = prefab.GetComponent<Character>();
//					string creatureName = character != null ? character.m_name : "Unknown";

//					log.Info($"=== CREATURE BEGIN: {prefab.name} ===");
//					log.Info($"Name token: {creatureName}");

//					if (characterDrop.m_drops == null || characterDrop.m_drops.Count == 0)
//					{
//						emptyDropTableCount++;
//						log.Info("Drop table: Empty");
//					}
//					else
//					{
//						log.Info($"Drop entries: {characterDrop.m_drops.Count}");

//						foreach (CharacterDrop.Drop drop in characterDrop.m_drops)
//						{
//							if (drop == null || drop.m_prefab == null)
//							{
//								log.Warn("Invalid drop entry.");
//								continue;
//							}

//							dropCount++;

//							log.Info($"  Item: {drop.m_prefab.name} | Min: {drop.m_amountMin} | Max bound: {drop.m_amountMax} | Chance: {drop.m_chance:P2}");
//							log.Info($"    Level multiplier: {drop.m_levelMultiplier} | Level multiplier not amount: {drop.m_levelMultiplierNotAmount} | One per player: {drop.m_onePerPlayer} | Don't scale: {drop.m_dontScale}");
//						}
//					}

//					log.Info($"=== CREATURE END: {prefab.name} ===");
//				}
//				catch (Exception ex)
//				{
//					errorCount++;
//					log.Error($"Failed to scan creature {prefab.name}: {ex}");
//				}
//			}

//			log.Info($"Unique registered prefabs: {prefabs.Count}");
//			log.Info($"Creature drop prefabs: {creatureCount}");
//			log.Info($"Valid drop entries: {dropCount}");
//			log.Info($"Empty drop tables: {emptyDropTableCount}");
//			log.Info($"Creature scan errors: {errorCount}");

//			log.Info("=== CREATURE DROP SCANNER END ===", footer: true);
//		}


//		// =======================================================================
//		// Pickables
//		// =======================================================================

//		private static void ScanPickables(ZNetScene instance)
//		{
//			log.Info("=== PICKABLE SCANNER START ===", header: true);
//			log.Info($"Automatic Progression Halt: {ConfigManager.AutomaticProgressionHaltEnabled.Value}");

//			int pickableCount = 0;
//			int errorCount = 0;

//			HashSet<GameObject> prefabs = CollectPrefabs(instance);

//			foreach (GameObject prefab in prefabs.OrderBy(x => x.name, StringComparer.Ordinal))
//			{
//				Pickable pickable = prefab.GetComponent<Pickable>();
//				if (pickable == null) continue;

//				pickableCount++;

//				try
//				{
//					log.Info($"=== PICKABLE BEGIN: {prefab.name} ===");

//					string itemName = pickable.m_itemPrefab != null ? pickable.m_itemPrefab.name : "None";

//					log.Info($"Primary item: {itemName}");
//					log.Info($"Override name: {pickable.m_overrideName}");
//					log.Info($"Amount: {pickable.m_amount} | Min scaled amount: {pickable.m_minAmountScaled} | Don't scale: {pickable.m_dontScale}");
//					log.Info($"Respawn time: {pickable.m_respawnTimeMinutes} minutes");
//					log.Info($"Default enabled: {pickable.m_defaultEnabled} | Default picked: {pickable.m_defaultPicked}");
//					log.Info($"Harvestable: {pickable.m_harvestable} | Harvesting skill: {pickable.m_pickRaiseSkill}");
//					log.Info($"Bonus yield: {pickable.m_bonusYieldAmount} | Max level bonus chance: {pickable.m_maxLevelBonusChance:P2}");

//					LogDropTable(pickable.m_extraDrops, "Extra drops");

//					log.Info($"=== PICKABLE END: {prefab.name} ===");
//				}
//				catch (Exception ex)
//				{
//					errorCount++;
//					log.Error($"Failed to scan Pickable {prefab.name}: {ex}");
//				}
//			}

//			log.Info($"Unique registered prefabs: {prefabs.Count}");
//			log.Info($"Pickable prefabs: {pickableCount}");
//			log.Info($"Pickable scan errors: {errorCount}");

//			log.Info("=== PICKABLE SCANNER END ===", footer: true);
//		}

//		// =======================================================================
//		// Pickable Items
//		// =======================================================================

//		private static void ScanPickableItems(ZNetScene instance)
//		{
//			log.Info("=== PICKABLE ITEM SCANNER START ===", header: true);
//			log.Info($"Automatic Progression Halt: {ConfigManager.AutomaticProgressionHaltEnabled.Value}");

//			int pickableItemCount = 0;
//			int errorCount = 0;

//			HashSet<GameObject> prefabs = CollectPrefabs(instance);

//			foreach (GameObject prefab in prefabs.OrderBy(x => x.name, StringComparer.Ordinal))
//			{
//				PickableItem pickableItem = prefab.GetComponent<PickableItem>();
//				if (pickableItem == null) continue;

//				pickableItemCount++;

//				try
//				{
//					log.Info($"=== PICKABLE ITEM BEGIN: {prefab.name} ===");

//					if (pickableItem.m_itemPrefab != null)
//					{
//						log.Info($"Fixed item: {pickableItem.m_itemPrefab.name}");
//						log.Info($"Configured stack: {pickableItem.m_stack}");
//						log.Info($"Item default stack: {pickableItem.m_itemPrefab.m_itemData.m_stack}");
//					}
//					else
//					{
//						log.Info("Fixed item: None");
//					}

//					if (pickableItem.m_randomItemPrefabs == null || pickableItem.m_randomItemPrefabs.Length == 0)
//					{
//						log.Info("Random items: None");
//					}
//					else
//					{
//						log.Info($"Random item entries: {pickableItem.m_randomItemPrefabs.Length}");
//						log.Info($"Random selection active: {pickableItem.m_itemPrefab == null}");

//						foreach (PickableItem.RandomItem randomItem in pickableItem.m_randomItemPrefabs)
//						{
//							if (randomItem.m_itemPrefab == null)
//							{
//								log.Warn("Invalid random item entry.");
//								continue;
//							}

//							log.Info($"  Item: {randomItem.m_itemPrefab.name} | Stack min: {randomItem.m_stackMin} | Stack max: {randomItem.m_stackMax}");
//						}
//					}

//					log.Info($"=== PICKABLE ITEM END: {prefab.name} ===");
//				}
//				catch (Exception ex)
//				{
//					errorCount++;
//					log.Error($"Failed to scan PickableItem {prefab.name}: {ex}");
//				}
//			}

//			log.Info($"Unique registered prefabs: {prefabs.Count}");
//			log.Info($"PickableItem prefabs: {pickableItemCount}");
//			log.Info($"PickableItem scan errors: {errorCount}");

//			log.Info("=== PICKABLE ITEM SCANNER END ===", footer: true);
//		}

//		// =======================================================================
//		// Mining Resources
//		// =======================================================================

//		private static void ScanMiningResources(ZNetScene instance)
//		{
//			log.Info("=== MINING RESOURCE SCANNER START ===", header: true);
//			log.Info($"Automatic Progression Halt: {ConfigManager.AutomaticProgressionHaltEnabled.Value}");

//			int mineRockCount = 0;
//			int mineRock5Count = 0;
//			int errorCount = 0;

//			HashSet<GameObject> prefabs = CollectPrefabs(instance);

//			foreach (GameObject prefab in prefabs.OrderBy(x => x.name, StringComparer.Ordinal))
//			{
//				MineRock mineRock = prefab.GetComponent<MineRock>();
//				MineRock5 mineRock5 = prefab.GetComponent<MineRock5>();

//				if (mineRock != null)
//				{
//					mineRockCount++;

//					try
//					{
//						log.Info($"=== MINEROCK BEGIN: {prefab.name} ===");

//						log.Info($"Name token: {mineRock.m_name}");
//						log.Info($"Health: {mineRock.m_health}");
//						log.Info($"Minimum tool tier: {mineRock.m_minToolTier}");
//						log.Info($"Remove when destroyed: {mineRock.m_removeWhenDestroyed}");

//						LogDropTable(mineRock.m_dropItems, "Mining drops");

//						log.Info($"=== MINEROCK END: {prefab.name} ===");
//					}
//					catch (Exception ex)
//					{
//						errorCount++;
//						log.Error($"Failed to scan MineRock {prefab.name}: {ex}");
//					}
//				}

//				if (mineRock5 != null)
//				{
//					mineRock5Count++;

//					try
//					{
//						log.Info($"=== MINEROCK5 BEGIN: {prefab.name} ===");

//						log.Info($"Name token: {mineRock5.m_name}");
//						log.Info($"Health: {mineRock5.m_health}");
//						log.Info($"Minimum tool tier: {mineRock5.m_minToolTier}");
//						log.Info($"Support check: {mineRock5.m_supportCheck}");

//						LogDropTable(mineRock5.m_dropItems, "Mining drops");

//						log.Info($"=== MINEROCK5 END: {prefab.name} ===");
//					}
//					catch (Exception ex)
//					{
//						errorCount++;
//						log.Error($"Failed to scan MineRock5 {prefab.name}: {ex}");
//					}
//				}
//			}

//			log.Info($"Unique registered prefabs: {prefabs.Count}");
//			log.Info($"MineRock prefabs: {mineRockCount}");
//			log.Info($"MineRock5 prefabs: {mineRock5Count}");
//			log.Info($"Total mining components: {mineRockCount + mineRock5Count}");
//			log.Info($"Mining resource scan errors: {errorCount}");

//			log.Info("=== MINING RESOURCE SCANNER END ===", footer: true);
//		}

//		// =======================================================================
//		// Trees and Logs
//		// =======================================================================

//		private static void ScanTreesAndLogs(ZNetScene instance)
//		{
//			log.Info("=== TREE AND LOG SCANNER START ===", header: true);
//			log.Info($"Automatic Progression Halt: {ConfigManager.AutomaticProgressionHaltEnabled.Value}");

//			int treeBaseCount = 0;
//			int treeLogCount = 0;
//			int errorCount = 0;

//			HashSet<GameObject> prefabs = CollectPrefabs(instance);

//			foreach (GameObject prefab in prefabs.OrderBy(x => x.name, StringComparer.Ordinal))
//			{
//				TreeBase treeBase = prefab.GetComponent<TreeBase>();
//				TreeLog treeLog = prefab.GetComponent<TreeLog>();

//				if (treeBase != null)
//				{
//					treeBaseCount++;

//					try
//					{
//						log.Info($"=== TREEBASE BEGIN: {prefab.name} ===");

//						log.Info($"Health: {treeBase.m_health}");
//						log.Info($"Minimum tool tier: {treeBase.m_minToolTier}");
//						log.Info($"Tree stat type: {treeBase.m_treeStatType}");

//						log.Info($"Log prefab: {(treeBase.m_logPrefab != null ? treeBase.m_logPrefab.name : "None")}");
//						log.Info($"Stump prefab: {(treeBase.m_stubPrefab != null ? treeBase.m_stubPrefab.name : "None")}");
//						log.Info($"Spawn on damage: {(treeBase.m_spawnOnDamage != null ? treeBase.m_spawnOnDamage.name : "None")}");

//						LogDropTable(treeBase.m_dropWhenDestroyed, "Tree destruction drops");

//						log.Info($"=== TREEBASE END: {prefab.name} ===");
//					}
//					catch (Exception ex)
//					{
//						errorCount++;
//						log.Error($"Failed to scan TreeBase {prefab.name}: {ex}");
//					}
//				}

//				if (treeLog != null)
//				{
//					treeLogCount++;

//					try
//					{
//						log.Info($"=== TREELOG BEGIN: {prefab.name} ===");

//						log.Info($"Health: {treeLog.m_health}");
//						log.Info($"Minimum tool tier: {treeLog.m_minToolTier}");

//						log.Info($"Sub-log prefab: {(treeLog.m_subLogPrefab != null ? treeLog.m_subLogPrefab.name : "None")}");
//						log.Info($"Sub-log spawn points: {treeLog.m_subLogPoints?.Length ?? 0}");
//						log.Info($"Use sub-log point rotation: {treeLog.m_useSubLogPointRotation}");

//						LogDropTable(treeLog.m_dropWhenDestroyed, "Log destruction drops");

//						log.Info($"=== TREELOG END: {prefab.name} ===");
//					}
//					catch (Exception ex)
//					{
//						errorCount++;
//						log.Error($"Failed to scan TreeLog {prefab.name}: {ex}");
//					}
//				}
//			}

//			log.Info($"Unique registered prefabs: {prefabs.Count}");
//			log.Info($"TreeBase prefabs: {treeBaseCount}");
//			log.Info($"TreeLog prefabs: {treeLogCount}");
//			log.Info($"Total tree and log components: {treeBaseCount + treeLogCount}");
//			log.Info($"Tree and log scan errors: {errorCount}");

//			log.Info("=== TREE AND LOG SCANNER END ===", footer: true);
//		}

//		// =======================================================================
//		// Containers
//		// =======================================================================

//		private static void ScanContainers(ZNetScene instance)
//		{
//			log.Info("=== CONTAINER SCANNER START ===", header: true);
//			log.Info($"Automatic Progression Halt: {ConfigManager.AutomaticProgressionHaltEnabled.Value}");

//			int containerCount = 0;
//			int errorCount = 0;

//			HashSet<GameObject> prefabs = CollectPrefabs(instance);

//			foreach (GameObject prefab in prefabs.OrderBy(x => x.name, StringComparer.Ordinal))
//			{
//				Container container = prefab.GetComponent<Container>();

//				if (container == null) continue;

//				containerCount++;

//				try
//				{
//					log.Info($"=== CONTAINER BEGIN: {prefab.name} ===");

//					log.Info($"Name token: {container.m_name}");
//					log.Info($"Inventory width: {container.m_width}");
//					log.Info($"Inventory height: {container.m_height}");
//					log.Info($"Inventory slots: {container.m_width * container.m_height}");
//					log.Info($"Privacy: {container.m_privacy}");
//					log.Info($"Check guard stone: {container.m_checkGuardStone}");
//					log.Info($"Auto destroy when empty: {container.m_autoDestroyEmpty}");

//					log.Info($"Has Piece component: {prefab.GetComponent<Piece>() != null}");
//					log.Info($"Has Destructible component: {prefab.GetComponent<Destructible>() != null}");
//					log.Info($"Has WearNTear component: {prefab.GetComponent<WearNTear>() != null}");
//					log.Info($"Has DropOnDestroyed component: {prefab.GetComponent<DropOnDestroyed>() != null}");

//					log.Info($"Destroyed loot prefab: {(container.m_destroyedLootPrefab != null ? container.m_destroyedLootPrefab.name : "None")}");

//					LogDropTable(container.m_defaultItems, "Default container loot");

//					log.Info($"=== CONTAINER END: {prefab.name} ===");
//				}
//				catch (Exception ex)
//				{
//					errorCount++;
//					log.Error($"Failed to scan Container {prefab.name}: {ex}");
//				}
//			}

//			log.Info($"Unique registered prefabs: {prefabs.Count}");
//			log.Info($"Container prefabs: {containerCount}");
//			log.Info($"Container scan errors: {errorCount}");

//			log.Info("=== CONTAINER SCANNER END ===", footer: true);
//		}

//		// =======================================================================
//		// Construction pieces
//		// =======================================================================

//		private static void ScanConstructionPieces(ZNetScene instance)
//		{
//			log.Info("=== CONSTRUCTION PIECE SCANNER START ===", header: true);
//			log.Info($"Automatic Progression Halt: {ConfigManager.AutomaticProgressionHaltEnabled.Value}");

//			int pieceCount = 0;
//			int recoverablePieceCount = 0;
//			int errorCount = 0;

//			HashSet<GameObject> prefabs = CollectPrefabs(instance);

//			foreach (GameObject prefab in prefabs.OrderBy(x => x.name, StringComparer.Ordinal))
//			{
//				Piece piece = prefab.GetComponent<Piece>();

//				if (piece == null) continue;

//				pieceCount++;

//				try
//				{
//					log.Info($"=== PIECE BEGIN: {prefab.name} ===");

//					log.Info($"Name token: {piece.m_name}");
//					log.Info($"Category: {piece.m_category}");
//					log.Info($"Usage: {piece.m_usage}");
//					log.Info($"Enabled: {piece.m_enabled}");
//					log.Info($"Can be removed: {piece.m_canBeRemoved}");
//					log.Info($"Only in biome: {piece.m_onlyInBiome}");

//					log.Info($"Has WearNTear component: {prefab.GetComponent<WearNTear>() != null}");
//					log.Info($"Has Destructible component: {prefab.GetComponent<Destructible>() != null}");
//					log.Info($"Has DropOnDestroyed component: {prefab.GetComponent<DropOnDestroyed>() != null}");
//					log.Info($"Has Container component: {prefab.GetComponent<Container>() != null}");

//					log.Info($"Destroyed loot prefab: {(piece.m_destroyedLootPrefab != null ? piece.m_destroyedLootPrefab.name : "None")}");

//					bool hasRecoverableResources = false;

//					if (piece.m_resources == null || piece.m_resources.Length == 0)
//					{
//						log.Info("Resources: Empty");
//					}
//					else
//					{
//						log.Info($"Resources: {piece.m_resources.Length} entries");

//						foreach (Piece.Requirement requirement in piece.m_resources)
//						{
//							if (requirement == null || requirement.m_resItem == null)
//							{
//								log.Warn("Invalid resource requirement.");
//								continue;
//							}

//							int naturalRecovery = requirement.m_recover && requirement.m_amount > 0
//								? Mathf.Max(1, requirement.m_amount / 3)
//								: 0;

//							if (naturalRecovery > 0)
//								hasRecoverableResources = true;

//							log.Info($"  Item: {requirement.m_resItem.name} | Amount: {requirement.m_amount} | Recoverable: {requirement.m_recover} | Natural recovery: {naturalRecovery}");
//						}
//					}

//					if (hasRecoverableResources)
//						recoverablePieceCount++;

//					log.Info($"Has recoverable resources: {hasRecoverableResources}");
//					log.Info($"=== PIECE END: {prefab.name} ===");
//				}
//				catch (Exception ex)
//				{
//					errorCount++;
//					log.Error($"Failed to scan Piece {prefab.name}: {ex}");
//				}
//			}

//			log.Info($"Unique registered prefabs: {prefabs.Count}");
//			log.Info($"Construction piece prefabs: {pieceCount}");
//			log.Info($"Pieces with recoverable resources: {recoverablePieceCount}");
//			log.Info($"Construction piece scan errors: {errorCount}");

//			log.Info("=== CONSTRUCTION PIECE SCANNER END ===", footer: true);
//		}

//		// =======================================================================
//		// Destructibles and DropOnDestroyed
//		// =======================================================================

//		private static void ScanDestructibles(ZNetScene instance)
//		{
//			log.Info("=== DESTRUCTIBLE SCANNER START ===", header: true);
//			log.Info($"Automatic Progression Halt: {ConfigManager.AutomaticProgressionHaltEnabled.Value}");

//			int prefabCount = 0;
//			int destructibleCount = 0;
//			int dropOnDestroyedCount = 0;
//			int combinedCount = 0;
//			int errorCount = 0;

//			HashSet<GameObject> prefabs = CollectPrefabs(instance);

//			foreach (GameObject prefab in prefabs.OrderBy(x => x.name, StringComparer.Ordinal))
//			{
//				Destructible destructible = prefab.GetComponent<Destructible>();
//				DropOnDestroyed dropOnDestroyed = prefab.GetComponent<DropOnDestroyed>();

//				if (destructible == null && dropOnDestroyed == null) continue;

//				prefabCount++;

//				if (destructible != null)
//					destructibleCount++;

//				if (dropOnDestroyed != null)
//					dropOnDestroyedCount++;

//				if (destructible != null && dropOnDestroyed != null)
//					combinedCount++;

//				try
//				{
//					log.Info($"=== DESTRUCTIBLE BEGIN: {prefab.name} ===");

//					log.Info($"Has Destructible component: {destructible != null}");
//					log.Info($"Has DropOnDestroyed component: {dropOnDestroyed != null}");
//					log.Info($"Has WearNTear component: {prefab.GetComponent<WearNTear>() != null}");
//					log.Info($"Has Piece component: {prefab.GetComponent<Piece>() != null}");
//					log.Info($"Has Pickable component: {prefab.GetComponent<Pickable>() != null}");
//					log.Info($"Has PickableItem component: {prefab.GetComponent<PickableItem>() != null}");
//					log.Info($"Has Container component: {prefab.GetComponent<Container>() != null}");
//					log.Info($"Has SpawnArea component: {prefab.GetComponent<SpawnArea>() != null}");
//					log.Info($"Has CreatureSpawner component: {prefab.GetComponent<CreatureSpawner>() != null}");

//					if (destructible != null)
//					{
//						log.Info("--- Destructible ---");

//						log.Info($"Destructible type: {destructible.m_destructibleType}");
//						log.Info($"Health: {destructible.m_health}");
//						log.Info($"Minimum tool tier: {destructible.m_minToolTier}");
//						log.Info($"Minimum damage threshold: {destructible.m_minDamageTreshold}");
//						log.Info($"Time to live: {destructible.m_ttl}");
//						log.Info($"Auto create fragments: {destructible.m_autoCreateFragments}");

//						log.Info($"Spawn when damaged: {(destructible.m_spawnWhenDamaged != null ? destructible.m_spawnWhenDamaged.name : "None")}");
//						log.Info($"Spawn when destroyed: {(destructible.m_spawnWhenDestroyed != null ? destructible.m_spawnWhenDestroyed.name : "None")}");

//						if (destructible.m_spawnWhenDestroyed != null)
//						{
//							GameObject spawnedPrefab = destructible.m_spawnWhenDestroyed;

//							log.Info($"  Spawned prefab has ItemDrop: {spawnedPrefab.GetComponent<ItemDrop>() != null}");
//							log.Info($"  Spawned prefab has Destructible: {spawnedPrefab.GetComponent<Destructible>() != null}");
//							log.Info($"  Spawned prefab has DropOnDestroyed: {spawnedPrefab.GetComponent<DropOnDestroyed>() != null}");
//							log.Info($"  Spawned prefab has MineRock: {spawnedPrefab.GetComponent<MineRock>() != null}");
//							log.Info($"  Spawned prefab has MineRock5: {spawnedPrefab.GetComponent<MineRock5>() != null}");
//							log.Info($"  Spawned prefab has Character: {spawnedPrefab.GetComponent<Character>() != null}");
//							log.Info($"  Spawned prefab has Pickable: {spawnedPrefab.GetComponent<Pickable>() != null}");
//							log.Info($"  Spawned prefab has Container: {spawnedPrefab.GetComponent<Container>() != null}");
//						}
//					}

//					if (dropOnDestroyed != null)
//					{
//						log.Info("--- DropOnDestroyed ---");

//						LogDropTable(dropOnDestroyed.m_dropWhenDestroyed, "Destruction drops");
//					}

//					log.Info($"=== DESTRUCTIBLE END: {prefab.name} ===");
//				}
//				catch (Exception ex)
//				{
//					errorCount++;
//					log.Error($"Failed to scan destructible prefab {prefab.name}: {ex}");
//				}
//			}

//			log.Info($"Unique registered prefabs: {prefabs.Count}");
//			log.Info($"Unique destructible or drop prefabs: {prefabCount}");
//			log.Info($"Destructible prefabs: {destructibleCount}");
//			log.Info($"DropOnDestroyed prefabs: {dropOnDestroyedCount}");
//			log.Info($"Prefabs with both components: {combinedCount}");
//			log.Info($"Destructible scan errors: {errorCount}");

//			log.Info("=== DESTRUCTIBLE SCANNER END ===", footer: true);
//		}

//		// =======================================================================
//		// Fishing bonus loot
//		// =======================================================================

//		private static void ScanFishingBonusLoot(ZNetScene instance)
//		{
//			log.Info("=== FISHING BONUS LOOT SCANNER START ===", header: true);
//			log.Info($"Automatic Progression Halt: {ConfigManager.AutomaticProgressionHaltEnabled.Value}");

//			int fishCount = 0;
//			int fishWithBonusLootCount = 0;
//			int emptyDropTableCount = 0;
//			int errorCount = 0;

//			HashSet<GameObject> prefabs = CollectPrefabs(instance);

//			foreach (GameObject prefab in prefabs.OrderBy(x => x.name, StringComparer.Ordinal))
//			{
//				Fish fish = prefab.GetComponent<Fish>();
//				if (fish == null) continue;

//				fishCount++;

//				try
//				{
//					log.Info($"=== FISH BEGIN: {prefab.name} ===");
//					log.Info($"Name token: {fish.m_name}");

//					DropTable bonusLoot = fish.m_extraDrops;

//					if (bonusLoot == null || bonusLoot.m_drops == null || bonusLoot.m_drops.Count == 0)
//						emptyDropTableCount++;
//					else
//						fishWithBonusLootCount++;

//					LogDropTable(bonusLoot, "Fishing bonus loot");

//					log.Info($"=== FISH END: {prefab.name} ===");
//				}
//				catch (Exception ex)
//				{
//					errorCount++;
//					log.Error($"Failed to scan fish {prefab.name}: {ex}");
//				}
//			}

//			log.Info($"Unique registered prefabs: {prefabs.Count}");
//			log.Info($"Fish prefabs: {fishCount}");
//			log.Info($"Fish with bonus loot entries: {fishWithBonusLootCount}");
//			log.Info($"Empty bonus loot tables: {emptyDropTableCount}");
//			log.Info($"Fishing scan errors: {errorCount}");

//			log.Info("=== FISHING BONUS LOOT SCANNER END ===", footer: true);
//		}

//		// =======================================================================
//		// Scanner helpers
//		// =======================================================================

//		private static HashSet<GameObject> CollectPrefabs(ZNetScene instance)
//		{
//			HashSet<GameObject> prefabs = new HashSet<GameObject>();

//			foreach (GameObject prefab in instance.m_prefabs)
//			{
//				if (prefab != null)
//					prefabs.Add(prefab);
//			}

//			foreach (GameObject prefab in instance.m_nonNetViewPrefabs)
//			{
//				if (prefab != null)
//					prefabs.Add(prefab);
//			}

//			return prefabs;
//		}

//		private static void LogDropTable(DropTable dropTable, string tableName)
//		{
//			if (dropTable == null || dropTable.m_drops == null || dropTable.m_drops.Count == 0)
//			{
//				log.Info($"{tableName}: Empty");
//				return;
//			}

//			log.Info($"{tableName}: {dropTable.m_drops.Count} entries");
//			log.Info($"  Drop min: {dropTable.m_dropMin} | Drop max: {dropTable.m_dropMax} | Table chance: {dropTable.m_dropChance:P2} | One of each: {dropTable.m_oneOfEach}");

//			foreach (DropTable.DropData drop in dropTable.m_drops)
//			{
//				if (drop.m_item == null)
//				{
//					log.Warn("Invalid drop table entry.");
//					continue;
//				}

//				log.Info($"  Item: {drop.m_item.name} | Stack min: {drop.m_stackMin} | Stack max: {drop.m_stackMax} | Weight: {drop.m_weight} | Don't scale: {drop.m_dontScale}");
//			}
//		}
//	}
//}
