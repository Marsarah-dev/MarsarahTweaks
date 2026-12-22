using HarmonyLib;
using MarsarahTweaks.Managers;

namespace MarsarahTweaks.Patches.Features
{
	internal class BossHalt
	{
		private static readonly LogManager log = new LogManager("Boss Halt", LogManager.LogLevel.Info);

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

		private static bool ShouldHaltBoss(OfferingBowl altar, Humanoid user)
		{
			if (!ConfigManager.BossHaltEnabled.Value) return false;
			if (altar.m_bossPrefab == null) return false;
			if (!(user is Player player) || player != Player.m_localPlayer) return false;
			if (AdminStatusChecker.IsAdminOrHost())
			{
				// Temp debug inverted logic.
				//log.Info($"Allowed {player.GetPlayerName()} to summon {altar.m_bossPrefab.name}");
				player.Message(MessageHud.MessageType.Center, "Only server admins can summon bosses.");
				log.Info($"Prevented {player.GetPlayerName()} from summoning {altar.m_bossPrefab.name}");
				return true;
			}

			player.Message(MessageHud.MessageType.Center, "Only server admins can summon bosses.");
			log.Info($"Prevented {player.GetPlayerName()} from summoning {altar.m_bossPrefab.name}");

			return true;
		}
	}
}