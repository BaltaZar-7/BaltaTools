#nullable disable
using HarmonyLib;
using Il2Cpp;
using System.Collections.Generic;
using UnityEngine;

namespace BaltaTools
{
    // Remembers the custom gear prefabs as they wake up, so the registries don't need
    // Resources.FindObjectsOfTypeAll<GearItem>() when their own cache is empty
    internal static class GearPrefabCache
    {
        private static readonly Dictionary<string, GearItem> _prefabs = new Dictionary<string, GearItem>();

        // Only the prefabs the registries look up
        private static readonly HashSet<string> _trackedNames = new HashSet<string>
        {
            "GEAR_ImprovisedSharpeningStone",
            "GEAR_ImprovisedRifleCleaningKit",
            "GEAR_SplittingAxe",
            "GEAR_SurvivalHatchet",
            "GEAR_ImprovisedPrybar",
        };

        public static void Remember(GearItem gearItem)
        {
            if (gearItem == null || gearItem.gameObject == null) return;

            string name = gearItem.gameObject.name;
            if (!_trackedNames.Contains(name)) return;

            // Keep the first live one, same as the registries' fallback scan
            if (_prefabs.TryGetValue(name, out GearItem known) && known != null) return;

            _prefabs[name] = gearItem;
        }

        public static GearItem Find(string prefabName)
        {
            if (_prefabs.TryGetValue(prefabName, out GearItem gearItem) && gearItem != null && gearItem.gameObject != null)
            {
                return gearItem;
            }
            return null;
        }
    }

    [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
    internal static class GearItem_Awake_PrefabCache_Patch
    {
        private static void Postfix(GearItem __instance)
        {
            GearPrefabCache.Remember(__instance);
        }
    }
}