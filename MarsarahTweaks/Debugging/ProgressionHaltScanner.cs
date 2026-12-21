
using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MarsarahTweaks.Managers;
using UnityEngine;

namespace MarsarahTweaks.Debugging
{
	internal class ProgressionHaltScanner
	{
		private static readonly LogManager log = new LogManager("Progression Halt Scanner", LogManager.LogLevel.Info);

		private const bool ScanCreatureDropsEnabled = false;

		[HarmonyPatch(typeof(ZNetScene), "Awake")]
		private static class ZNetScene_Awake_Patch
		{
			private static void Postfix(ZNetScene __instance)
			{
				if (__instance == null) return;

				try
				{
					if (ScanCreatureDropsEnabled)
						ScanCreatureDrops(__instance);
				}
				catch (Exception ex)
				{
					log.Error($"Progression Halt Scanner failed: {ex}");
				}
			}
		}

		// =======================================================================
		// Creature drops
		// =======================================================================

		private static void ScanCreatureDrops(ZNetScene instance)
		{
			log.Info("=== CREATURE DROP SCANNER START ===", header: true);

			log.Info($"Automatic Progression Halt: {ConfigManager.AutomaticProgressionHaltEnabled.Value}");
			log.Info($"Better Creature Drops: {ConfigManager.BetterDropsEnabled.Value}");
			log.Info($"Better Trophy Drop Rates: {ConfigManager.BetterTrophyDropsEnabled.Value}");

			if (ConfigManager.AutomaticProgressionHaltEnabled.Value ||
				ConfigManager.BetterDropsEnabled.Value ||
				ConfigManager.BetterTrophyDropsEnabled.Value)
			{
				log.Warn("One or more progression or drop modification configs are enabled.");
			}

			int creatureCount = 0;
			int dropCount = 0;
			int emptyDropTableCount = 0;
			int errorCount = 0;

			HashSet<GameObject> prefabs = new HashSet<GameObject>();

			foreach (GameObject prefab in instance.m_prefabs)
			{
				if (prefab != null)
					prefabs.Add(prefab);
			}

			foreach (GameObject prefab in instance.m_nonNetViewPrefabs)
			{
				if (prefab != null)
					prefabs.Add(prefab);
			}

			foreach (GameObject prefab in prefabs.OrderBy(x => x.name, StringComparer.Ordinal))
			{
				CharacterDrop characterDrop = prefab.GetComponent<CharacterDrop>();
				if (characterDrop == null) continue;

				creatureCount++;

				try
				{
					Character character = prefab.GetComponent<Character>();
					string creatureName = character != null ? character.m_name : "Unknown";

					log.Info($"=== CREATURE BEGIN: {prefab.name} ===");
					log.Info($"Name token: {creatureName}");

					if (characterDrop.m_drops == null || characterDrop.m_drops.Count == 0)
					{
						emptyDropTableCount++;
						log.Info("Drop table: Empty");
					}
					else
					{
						log.Info($"Drop entries: {characterDrop.m_drops.Count}");

						foreach (CharacterDrop.Drop drop in characterDrop.m_drops)
						{
							if (drop == null || drop.m_prefab == null)
							{
								log.Warn("Invalid drop entry.");
								continue;
							}

							dropCount++;

							log.Info($"  Item: {drop.m_prefab.name} | Min: {drop.m_amountMin} | Max bound: {drop.m_amountMax} | Chance: {drop.m_chance:P2}");
							log.Info($"    Level multiplier: {drop.m_levelMultiplier} | Level multiplier not amount: {drop.m_levelMultiplierNotAmount} | One per player: {drop.m_onePerPlayer} | Don't scale: {drop.m_dontScale}");
						}
					}

					log.Info($"=== CREATURE END: {prefab.name} ===");
				}
				catch (Exception ex)
				{
					errorCount++;
					log.Error($"Failed to scan creature {prefab.name}: {ex}");
				}
			}

			log.Info($"Unique registered prefabs: {prefabs.Count}");
			log.Info($"Creature drop prefabs: {creatureCount}");
			log.Info($"Valid drop entries: {dropCount}");
			log.Info($"Empty drop tables: {emptyDropTableCount}");
			log.Info($"Creature scan errors: {errorCount}");

			log.Info("=== CREATURE DROP SCANNER END ===", footer: true);
		}
	}
}
