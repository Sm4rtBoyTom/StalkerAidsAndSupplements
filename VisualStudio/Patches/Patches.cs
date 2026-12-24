using Il2CppTLD.Gear;
using Il2CppTLD.IntBackedUnit;

namespace StalkerAidsAndSupplementsMod
{
    internal class GearItemPatches
    {
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        internal class Patch_SleepingPills
        {
            internal static void Postfix(GearItem __instance)
            {
                if (__instance == null) return;

                if (__instance.name.Contains("GEAR_SleepingPills"))
                {
                    __instance.GearItemData.m_Type = GearType.FirstAid;

                    FoodItem food = __instance.gameObject.GetComponent<FoodItem>() ?? __instance.gameObject.AddComponent<FoodItem>();
                    if (food == null) return;

                    FoodStatEffect Fatigue = __instance.gameObject.GetComponent<FoodStatEffect>() ?? __instance.gameObject.AddComponent<FoodStatEffect>();
                    if (Fatigue == null) return;

                    ConditionRestBuff Rest = __instance.gameObject.GetComponent<ConditionRestBuff>() ?? __instance.gameObject.AddComponent<ConditionRestBuff>();
                    if (Rest == null) return;

                    food.m_MustConsumeAll = true;

                    Fatigue.m_Effect = 70;
                    Fatigue.m_Stat = FoodStatEffect.StatType.Fatigue;

                    Rest.m_ConditionRestBonus = 2.5f;
                    Rest.m_NumHoursRestAffected = 8;
                }
            }
        }
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        internal class Patch_BottleCaffeine
        {
            internal static void Postfix(GearItem __instance)
            {
                if (__instance.name.Contains("GEAR_BottleCaffeine"))
                {
                    if (__instance == null) return;

                    IngestedCarryCapacityBuff carryBuff = __instance.gameObject.GetComponent<IngestedCarryCapacityBuff>() ?? __instance.gameObject.AddComponent<IngestedCarryCapacityBuff>();
                    if (carryBuff == null) return;

                    FoodItem food = __instance.gameObject.GetComponent<FoodItem>() ?? __instance.gameObject.AddComponent<FoodItem>();
                    if (food == null) return;

                    carryBuff.m_BuffIcon = "ico_carry";
                    carryBuff.m_BuffAppliedText = new LocalizedString { m_LocalizationID = "GAMEPLAY_CarryBuffApplied" };
                    carryBuff.m_BuffTypeText = new LocalizedString { m_LocalizationID = "GAMEPLAY_CarryBuffType" };
                    carryBuff.m_CarryCapacityBuffDurationInHours = 2;
                    carryBuff.m_CarryCapacityChange = ItemWeight.FromKilograms(1.5f);

                    food.m_MustConsumeAll = true;
                }
            }
        }
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        internal class Patch_FirstAidKit
        {
            internal static void Postfix(GearItem __instance)
            {
                if (__instance == null) return;

                if (__instance.name.Contains("GEAR_FirstAidKitPainkiller"))
                {
                    FirstAidItem FirstAid = __instance.gameObject.GetComponent<FirstAidItem>() ?? __instance.gameObject.AddComponent<FirstAidItem>();
                    if (FirstAid == null) return;

                    ConditionOverTimeBuff Condition = __instance.gameObject.GetComponent<ConditionOverTimeBuff>() ?? __instance.gameObject.AddComponent<ConditionOverTimeBuff>();
                    if (Condition == null) return;

                    FirstAid.m_LocalizedRemedyText = new LocalizedString { m_LocalizationID = "GAMEPLAY_ApplyBandage" };
                    FirstAid.m_LocalizedProgressBarMessage = new LocalizedString { m_LocalizationID = "GAMEPLAY_FAKUsing" };
                    FirstAid.m_LocalizedInspectModeUseText = new LocalizedString { m_LocalizationID = "GAMEPLAY_TakePainkillers" };
                    FirstAid.m_AppliesBandage = false;

                    Condition.m_ConditionIncreasePerHour = 6;
                    Condition.m_NumHours = 5;
                }
            }
        }
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        internal class Patch_NaturalBandage
        {
            internal static void Postfix(GearItem __instance)
            {
                if (__instance == null) return;

                if (__instance.name.Contains("GEAR_NaturalBandage"))
                {
                    FirstAidItem FirstAid = __instance.gameObject.GetComponent<FirstAidItem>() ?? __instance.gameObject.AddComponent<FirstAidItem>();
                    if (FirstAid == null) return;

                    ConditionOverTimeBuff Condition = __instance.gameObject.GetComponent<ConditionOverTimeBuff>() ?? __instance.gameObject.AddComponent<ConditionOverTimeBuff>();
                    if (Condition == null) return;

                    FirstAid.m_LocalizedRemedyText = new LocalizedString { m_LocalizationID = "GAMEPLAY_ApplyBandage" };
                    FirstAid.m_LocalizedProgressBarMessage = new LocalizedString { m_LocalizationID = "GAMEPLAY_ApplyingBandage" };
                    FirstAid.m_LocalizedInspectModeUseText = new LocalizedString { m_LocalizationID = "GAMEPLAY_APPLY" };
                    FirstAid.m_StabalizesSprains = true;
                    FirstAid.m_AppliesBandage = true;

                    Condition.m_ConditionIncreasePerHour = 2f;
                    Condition.m_NumHours = 2;
                }
            }
        }
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        internal class Patch_Ibuprofen
        {
            internal static void Postfix(GearItem __instance)
            {
                if (__instance == null) return;

                if (__instance.name.Contains("GEAR_PainkillerIbuprofen"))
                {
                    FirstAidItem firstaid = __instance.gameObject.GetComponent<FirstAidItem>() ?? __instance.gameObject.AddComponent<FirstAidItem>();
                    if (firstaid == null) return;

                    firstaid.m_AppliesSutures = true;
                    firstaid.m_LocalizedInspectModeUseText = new LocalizedString { m_LocalizationID = "GAMEPLAY_USE" };
                    firstaid.m_LocalizedProgressBarMessage = new LocalizedString { m_LocalizationID = "GAMEPLAY_TakingPainkillers" };
                    firstaid.m_LocalizedRemedyText = new LocalizedString { m_LocalizationID = "GAMEPLAY_TakePainkillers" };
                }
            }
        }
        [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.FirstAidConsumed))]
        internal class Patch_IbuprofenHeadacheCure
        {
            internal static void Postfix(PlayerManager __instance, GearItem gi)
            {
                if (__instance == null || gi == null) return;

                FirstAidItem fia = GameManager.GetPlayerManagerComponent().m_FirstAidItemUsed;
                if (fia == null) return;

                Headache headache = GameManager.GetHeadacheComponent();
                if (headache == null) return;

                if (fia.name.Contains("GEAR_PainkillerIbuprofen"))
                {
                    if (!headache.HasHeadache()) return;

                    headache.Cure();
                }
            }
        }
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        internal class Patch_Morphine
        {
            internal static void Postfix(GearItem __instance)
            {
                if (__instance.name.Contains("GEAR_PainkillerMorphineVial"))
                {
                    if (__instance == null) return;

                    FirstAidItem firstAid = __instance.gameObject.GetComponent<FirstAidItem>() ?? __instance.gameObject.AddComponent<FirstAidItem>();
                    if (firstAid == null) return;

                    firstAid.m_AppliesSutures = true;
                    firstAid.m_KillsPain = true;
                    firstAid.m_TimeToUseSeconds = 4;
                    firstAid.m_UnitsPerUse = 1;
                    firstAid.m_UseAudio = "Play_FirstAidAntiseptic";
                    firstAid.m_LocalizedInspectModeUseText = new LocalizedString { m_LocalizationID = "GAMEPLAY_USE" }; //Remedy Localization for progress bar text - same principle for every patch
                    firstAid.m_LocalizedProgressBarMessage = new LocalizedString { m_LocalizationID = "GAMEPLAY_InjectingMorphine" };
                    firstAid.m_LocalizedRemedyText = new LocalizedString { m_LocalizationID = "GAMEPLAY_TakePainkillers" };
                }
            }
        }
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        internal class Patch_EnergyDrink
        {
            internal static void Postfix(GearItem __instance)
            {
                if (!Settings.instance.EnableEnergyDrink) return;
                if (__instance == null) return;

                if (__instance.name.Contains("GEAR_SodaEnergy")) //Energy Drink Rebalance
                {
                    FatigueBuff fatigue = __instance.gameObject.GetComponent<FatigueBuff>() ?? __instance.gameObject.AddComponent<FatigueBuff>();
                    if (fatigue == null) return;

                    EnergyBoostItem energyBoost = __instance.gameObject.GetComponent<EnergyBoostItem>() ?? __instance.gameObject.AddComponent<EnergyBoostItem>();
                    if (energyBoost == null) return;

                    FoodMaxStatBuff statBuff = __instance.gameObject.GetComponent<FoodMaxStatBuff>() ?? __instance.gameObject.AddComponent<FoodMaxStatBuff>();
                    if (statBuff == null) return;

                    IngestedCarryCapacityBuff carryCapacityBuff = __instance.gameObject.GetComponent<IngestedCarryCapacityBuff>() ?? __instance.gameObject.AddComponent<IngestedCarryCapacityBuff>();
                    if (carryCapacityBuff == null) return;

                    fatigue.m_DurationHours = 1.5f;
                    fatigue.m_InitialPercentDecrease = 0;
                    fatigue.m_RateOfIncreaseScale = 0.5f;

                    energyBoost.m_BoostDurationHours = 1.25f;
                    energyBoost.m_FatigueEndingIncrease = 15;
                    energyBoost.m_FatigueInitialDecrease = 45;
                    energyBoost.m_StaminaEndingDecrease = 35;
                    energyBoost.m_StaminaInitialIncrease = 50;

                    statBuff.m_Stat = FoodMaxStatBuff.StatType.Stamina;
                    statBuff.m_CanStack = true;
                    statBuff.m_TimeActiveHours = 1.5f;
                    statBuff.m_Buff = 20;

                    carryCapacityBuff.m_BuffIcon = "ico_carry";
                    carryCapacityBuff.m_CarryCapacityBuffDurationInHours = 1.5f;
                    carryCapacityBuff.m_CarryCapacityChange = ItemWeight.FromKilograms(2f);
                    carryCapacityBuff.m_BuffAppliedText = new LocalizedString { m_LocalizationID = "GAMEPLAY_CarryBuffApplied" };
                    carryCapacityBuff.m_BuffTypeText = new LocalizedString { m_LocalizationID = "GAMEPLAY_CarryBuffType" };
                }
            }
        }
    } 
}













