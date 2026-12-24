using Il2CppGearList = Il2CppSystem.Collections.Generic.List<Il2Cpp.GearItem>;

namespace StalkerAidsAndSupplements
{
    internal static class RadialExclusions
    {
        private static bool IsAnabiotics(GearItem gi)
        {
            if (gi == null) return false;
            return gi.name == "GEAR_Anabiotics";
        }
        private static bool IsSleepingPills(GearItem gi)
        {
            if (gi == null) return false;
            return gi.name == "GEAR_SleepingPills";
        }
        [HarmonyPatch(typeof(Panel_ActionsRadial), nameof(Panel_ActionsRadial.GetFoodItemsInInventory))]
        private static class FilterRadialFoods
        {
            private static void Postfix(Il2CppGearList __result)
            {
                if (__result == null) return;

                for (int i = __result.Count - 1; i >= 0; i--)
                {
                    if (IsSleepingPills(__result[i])) __result.RemoveAt(i);
                }
            }
        }
        [HarmonyPatch(typeof(Panel_ActionsRadial), nameof(Panel_ActionsRadial.GetDrinkItemsInInventory))]
        private static class FilterRadialDrinks
        {
            private static void Postfix(Il2CppGearList __result)
            {
                if (__result == null) return;

                for (int i = __result.Count - 1; i >= 0; i--)
                {
                    if (IsAnabiotics(__result[i])) __result.RemoveAt(i);
                }
            }
        }
    }
    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.UseFirstAidItem))] //This hides the HUD message saying: "Treatment did not do anything." and suppresses Voiceline when Treatment "fails"
    internal class RemedyHUDMessageAndVODdisable
    {
        internal static void Postfix(PlayerManager __instance, GearItem gi)
        {
            if (__instance == null || gi == null) return;

            FirstAidItem fia = GameManager.GetPlayerManagerComponent().m_FirstAidItemUsed;
            if (fia == null) return;

            if (fia.name.Contains("GEAR_PainkillerMorphineVial") 
                || fia.name.Contains("GEAR_PainkillerIbuprofen")
                || fia.name.Contains("GEAR_FirstAidKitPainkiller")
                || fia.name.Contains("GEAR_NaturalBandage")
                || fia.name.ToLowerInvariant().Contains("Sugar")
                || fia.name.ToLowerInvariant().Contains("Jam"))
            {
                InterfaceManager.GetPanel<Panel_HUD>().m_Label_Message.fontSize = 0;
                GameManager.GetPlayerManagerComponent().m_TreatmentFailedAudio = "Play_VOCatchBreath";
            }
            else
            {
                InterfaceManager.GetPanel<Panel_HUD>().m_Label_Message.fontSize = 14;
                GameManager.GetPlayerManagerComponent().m_TreatmentFailedAudio = "Play_FailGeneralSwitch";
            }
        }
    }
    [HarmonyPatch(typeof(ItemDescriptionPage), nameof(ItemDescriptionPage.UpdateButtons))]
    internal class EquipButtonCustomLocalizedText
    {
        internal static void Postfix(ItemDescriptionPage __instance, GearItem gi)
        {
            if (__instance == null || gi == null) return;

            if (gi.name == "GEAR_PainkillerMorphineVial")
            {
                __instance.m_Label_MouseButtonEquip.text = Localization.Get("GAMEPLAY_MorphineUse");

            }
            if (gi.name == "GEAR_FirstAidKitPainkiller")
            {
                __instance.m_Label_MouseButtonEquip.text = Localization.Get("GAMEPLAY_FAKUse");
            }
            if (gi.name == "GEAR_SleepingPills")
            {
                __instance.m_Label_MouseButtonEquip.text = Localization.Get("GAMEPLAY_SleepingPillsUse");
            }
            if (gi.name == "GEAR_Anabiotics")
            {
                __instance.m_Label_MouseButtonEquip.text = Localization.Get("GAMEPLAY_AnabioticsUse");
            }
        }
    }
    [HarmonyPatch(typeof(Panel_GenericProgressBar), nameof(Panel_GenericProgressBar.UpdateActiveBars))]
    internal class ProgressBarCustomLocalizedText
    {
        internal static void Postfix(Panel_GenericProgressBar __instance)
        {
            if (__instance == null) return;

            PlayerManager PM = GameManager.GetPlayerManagerComponent();
            if (PM == null) return;

            if (PM.m_FoodItemEaten == null) return;
            if (PM.IsTreatingAffliction()) return;
            if (PM.m_FirstAidItemUsed != null) return;

            if (PM.m_FoodItemEaten.name.Contains("GEAR_SleepingPills"))
            {
                __instance.m_ProgressBarNameLabel.text = Localization.Get("GAMEPLAY_SleepingPillsProgressBarMsg");
            }
            if (PM.m_FoodItemEaten.name.Contains("GEAR_Anabiotics"))
            {
                __instance.m_ProgressBarNameLabel.text = Localization.Get("GAMEPLAY_AnabioticsProgressBarMsg");
            }
        }
    }

}
