
//using HarmonyLib;
//using MarsarahTweaks.Managers;
//using UnityEngine;

//namespace MarsarahTweaks.Patches
//{
//	internal class PrefabHitLogger
//	{
//		private static readonly LogManager log = new LogManager("Prefab Hit Logger", LogManager.LogLevel.Info);

//		private const bool HitLoggerEnabled = true;

//		private static void LogPrefab(Component component, string action)
//		{
//			if (!HitLoggerEnabled || component == null) return;

//			string prefabName = Utils.GetPrefabName(component.gameObject);
//			log.Info($"[{component.GetType().Name}] {action}: {prefabName}");
//		}

//		[HarmonyPatch(typeof(MineRock), "Damage")]
//		private static class MineRockLogger_Patch
//		{
//			private static void Prefix(MineRock __instance)
//			{
//				LogPrefab(__instance, "Hit");
//			}
//		}

//		[HarmonyPatch(typeof(MineRock5), "Damage")]
//		private static class MineRock5Logger_Patch
//		{
//			private static void Prefix(MineRock5 __instance)
//			{
//				LogPrefab(__instance, "Hit");
//			}
//		}

//		[HarmonyPatch(typeof(Destructible), "Damage")]
//		private static class DestructibleLogger_Patch
//		{
//			private static void Prefix(Destructible __instance)
//			{
//				LogPrefab(__instance, "Hit");
//			}
//		}

//		[HarmonyPatch(typeof(TreeBase), "Damage")]
//		private static class TreeBaseLogger_Patch
//		{
//			private static void Prefix(TreeBase __instance)
//			{
//				LogPrefab(__instance, "Hit");
//			}
//		}

//		[HarmonyPatch(typeof(TreeLog), "Damage")]
//		private static class TreeLogLogger_Patch
//		{
//			private static void Prefix(TreeLog __instance)
//			{
//				LogPrefab(__instance, "Hit");
//			}
//		}

//		[HarmonyPatch(typeof(DropOnDestroyed), "OnDestroyed")]
//		private static class DropOnDestroyedLogger_Patch
//		{
//			private static void Prefix(DropOnDestroyed __instance)
//			{
//				LogPrefab(__instance, "Destroyed");
//			}
//		}
//	}
//}
