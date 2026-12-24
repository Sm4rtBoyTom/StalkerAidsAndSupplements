using Il2CppTLD.Gear;
using StalkerAidsAndSupplementsMod.Afflictions;

namespace StalkerAidsAndSupplementsMod
{
    internal class BlueprintPatches
    {
        private static BlueprintData FindBlueprint(BlueprintManager manager)
        {
            if (manager == null || manager.m_AllBlueprints == null) return null;

            foreach (BlueprintData blueprint in manager.m_AllBlueprints)
            {
                if (blueprint.name == "BP_NaturalBandage")
                    return blueprint;
            }
            return null;
        }

        internal static bool IsUnlocked()
        {
            BlueprintManager manager = BlueprintManager.Instance;
            if (manager == null || manager.m_AllBlueprints == null) return false;

            return manager.IsBlueprintUnlocked("BP_NaturalBandage", false);
        }

        [HarmonyPatch(typeof(BlueprintManager), nameof(BlueprintManager.LoadAddressableBlueprints))]
        internal static class BlueprintLock
        {
            private static void Postfix(BlueprintManager __instance)
            {
                BlueprintData blueprint = FindBlueprint(__instance);
                if (blueprint == null) return;

                blueprint.m_Locked = true;
                blueprint.m_IgnoreLockInSurvival = false;
            }
        }

        [HarmonyPatch(typeof(BlueprintManager), nameof(BlueprintManager.Deserialize))]
        internal static class SyncLockWithSave
        {
            private static void Postfix(string text)
            {
                BlueprintManager manager = BlueprintManager.Instance;
                BlueprintData blueprint = FindBlueprint(manager);
                if (blueprint == null) return;

                bool earned = text != null && text.Contains("GEAR_NaturalBandage");

                if (earned)
                {
                    if (blueprint.m_Locked)
                        manager.UnlockSilent(blueprint);
                }
                else
                {
                    blueprint.m_Locked = true;
                }
            }
        }
        [HarmonyPatch(typeof(Inventory), nameof(Inventory.AddGear))]
        internal static class UnlockOnNotePickUp
        {
            private static void Postfix(GearItem gi)
            {
                if (gi == null || !gi.name.ToLowerInvariant().Contains("naturalbandage")) return;
                if (SmokingDataManager.Instance.WasShown()) return;

                BlueprintManager manager = BlueprintManager.Instance;
                BlueprintData blueprint = FindBlueprint(manager);
                if (blueprint == null || !blueprint.m_Locked) return;

                manager.UnlockWithNotification(blueprint);
                SmokingDataManager.Instance.MarkShown();
            }
        }
    }
}
