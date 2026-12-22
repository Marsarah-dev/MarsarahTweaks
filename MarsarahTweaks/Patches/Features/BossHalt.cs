using HarmonyLib;
using MarsarahTweaks.Managers;

namespace MarsarahTweaks.Patches.Features
{
	internal class BossHalt
	{
		private static readonly LogManager log = new LogManager("Boss Halt", LogManager.LogLevel.Warning);

		[HarmonyPatch(typeof(OfferingBowl), nameof(OfferingBowl.Interact))]
		static class OfferingBowlInteract_Patch
		{
			static bool Prefix(OfferingBowl __instance, Humanoid user, bool hold, ref bool __result)
			{
				if (hold) return true;
				if (!ShouldHaltBoss(__instance, user)) return true;

				__result = false;
				return false;
			}
		}

		[HarmonyPatch(typeof(OfferingBowl), nameof(OfferingBowl.UseItem))]
		static class OfferingBowlUseItem_Patch
		{
			static bool Prefix(OfferingBowl __instance, Humanoid user, ref bool __result)
			{
				if (!ShouldHaltBoss(__instance, user)) return true;

				__result = true;
				return false;
			}
		}

		[HarmonyPatch(typeof(Door), nameof(Door.Interact))]
		static class DoorInteract_Patch
		{
			static bool Prefix(Door __instance, Humanoid character, bool hold, ref bool __result)
			{
				if (hold) return true;
				if (!ShouldHaltQueenDoor(__instance, character)) return true;

				__result = false;
				return false;
			}
		}

		[HarmonyPatch(typeof(Door), nameof(Door.UseItem))]
		static class DoorUseItem_Patch
		{
			static bool Prefix(Door __instance, Humanoid user, ref bool __result)
			{
				if (!ShouldHaltQueenDoor(__instance, user)) return true;

				__result = true;
				return false;
			}
		}

		private static bool ShouldHaltBoss(OfferingBowl altar, Humanoid user)
		{
			if (ConfigManager.BossHaltMode.Value == ConfigManager.BossHaltOption.Off) return false;
			if (altar.m_bossPrefab == null) return false;
			if (!(user is Player player) || player != Player.m_localPlayer) return false;

			Character boss = altar.m_bossPrefab.GetComponent<Character>();

			if (boss != null && CanAnyoneSummon(boss.m_defeatSetGlobalKey))
			{
				log.Info($"Allowed {player.GetPlayerName()} to summon previously defeated boss {altar.m_bossPrefab.name}");
				return false;
			}

			if (AdminStatusChecker.IsAdminOrHost())
			{
				log.Info($"Allowed {player.GetPlayerName()} to summon {altar.m_bossPrefab.name}");
				return false;
			}

			player.Message(MessageHud.MessageType.Center, "Only server admins can summon this boss.");
			log.Info($"Prevented {player.GetPlayerName()} from summoning {altar.m_bossPrefab.name}");

			return true;
		}

		private static bool ShouldHaltQueenDoor(Door door, Humanoid user)
		{
			if (ConfigManager.BossHaltMode.Value == ConfigManager.BossHaltOption.Off) return false;
			if (door.m_name != "$piece_queendoor") return false;
			if (!(user is Player player) || player != Player.m_localPlayer) return false;

			if (CanAnyoneSummon("defeated_queen"))
			{
				log.Info($"Allowed {player.GetPlayerName()} to open the Queen's door because the Queen has already been defeated");
				return false;
			}

			if (AdminStatusChecker.IsAdminOrHost())
			{
				log.Info($"Allowed {player.GetPlayerName()} to open the Queen's door");
				return false;
			}

			player.Message(MessageHud.MessageType.Center, "Only server admins can open this door.");
			log.Info($"Prevented {player.GetPlayerName()} from opening the Queen's door");

			return true;
		}

		private static bool CanAnyoneSummon(string globalKey)
		{
			if (ConfigManager.BossHaltMode.Value != ConfigManager.BossHaltOption.FirstSummonOnly) return false;
			if (string.IsNullOrEmpty(globalKey)) return false;
			if (ZoneSystem.instance == null) return false;

			bool bossDefeated = ZoneSystem.instance.GetGlobalKey(globalKey);
			log.Info($"Global key: {globalKey} | Boss defeated: {bossDefeated}");

			return bossDefeated;
		}
	}
}