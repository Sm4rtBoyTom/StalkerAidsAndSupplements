using Il2CppTLD.Gear;
using UnityEngine.AddressableAssets;

namespace StalkerAidsAndSupplementsMod
{
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
    internal class Anabiotics
    {
        internal static void Postfix(GearItem __instance) // Regular GearItem Patches
        {
            if (__instance.name.Contains("GEAR_Anabiotics"))
            {
                FoodItem food = __instance.gameObject.GetComponent<FoodItem>();
                if (food == null) return;
                
                food.m_MustConsumeAll = true;

                CabinFeverReductionBuff cabinfever = __instance.gameObject.GetComponent<CabinFeverReductionBuff>() ?? __instance.gameObject.AddComponent<CabinFeverReductionBuff>();
                if (cabinfever == null) return;

                FoodStatEffect fatigue = __instance.gameObject.GetComponent<FoodStatEffect>() ?? __instance.gameObject.AddComponent<FoodStatEffect>();
                if (fatigue == null) return;

                ConditionRestBuff Rest = __instance.gameObject.GetComponent<ConditionRestBuff>() ?? __instance.gameObject.AddComponent<ConditionRestBuff>();
                if (Rest == null) return;

                cabinfever.m_BuffAppliedText = new LocalizedString { m_LocalizationID = "GAMEPLAY_CabinFeverReductionApplied" };
                cabinfever.m_BuffTypeText = new LocalizedString { m_LocalizationID = "GAMEPLAY_CabinFeverReductionType" };
                cabinfever.m_BuffCooldownInHours = 36;
                cabinfever.m_BuffIcon = "ico_injury_cabinFever";
                cabinfever.m_FeverReductionInHours = 24;
                cabinfever.m_RiskReductionInHours = 120;

                fatigue.m_Effect = 100;
                fatigue.m_Stat = FoodStatEffect.StatType.Fatigue;

                Rest.m_ConditionRestBonus = 4;
                Rest.m_NumHoursRestAffected = 8;
            }
        }
    }
    [HarmonyPatch(typeof(FoodItem), nameof(FoodItem.ApplyNutrition))] //This patch checks if the GearItem has been eaten
    internal class AnabioticsBlackOutPatch
    {
        private static GearItem tempBedroll = null;

        internal static void Postfix(FoodItem __instance)
        {
            if (__instance == null) return;

            string foodName = __instance.name;

            if (foodName.Contains("GEAR_Anabiotics"))
            {
                GameManager.GetPlayerManagerComponent().m_FreezeMovement = true; //Once eating is finished - freeze movement
                HUDMessage.AddMessage(Localization.Get("GAMEPLAY_BlackOutText"), 7f, true, true);
                MelonCoroutines.Start(FadeAfterSeconds(3.5f)); //Starts a 3.5 second countdown
            }
        }
        static System.Collections.IEnumerator FadeAfterSeconds(float delay)
        {
            yield return new WaitForSeconds(delay);

            InterfaceManager.GetPanel<Panel_HUD>().Enable(false); 

            float FadeAlpha = 0f;
            float fadeEndAlpha = 1f;
            float fadeDuration = 5f;

            CameraFade.Fade(FadeAlpha, fadeEndAlpha, fadeDuration);

            yield return new WaitForSeconds(fadeDuration); // After screen fades create a temporary bedroll to sleep in

            GearItem bedrollPrefab = Addressables.LoadAssetAsync<GameObject>("GEAR_BedRoll").WaitForCompletion().GetComponent<GearItem>();

            if (bedrollPrefab != null)
            {
                GameObject bedrollObject = GearItem.InstantiateDepletedGearPrefab(bedrollPrefab.gameObject);
                tempBedroll = bedrollObject.GetComponent<GearItem>();

                if (tempBedroll != null)
                {
                    tempBedroll.m_CurrentHP = Mathf.Max(2f, tempBedroll.m_CurrentHP);
                    tempBedroll.m_WornOut = false;
                    tempBedroll.m_InPlayerInventory = false;
                    tempBedroll.gameObject.transform.position = GameManager.GetPlayerTransform().position;
                    tempBedroll.gameObject.SetActive(true);

                    Bed bedComponent = tempBedroll.GetComponent<Bed>();
                    if (bedComponent != null)
                    {
                        bedComponent.m_OpenAudio = ""; 
                        bedComponent.m_CloseAudio = "";
                        bedComponent.SetState(BedRollState.Placed);

                        Rest rest = GameManager.GetRestComponent();

                        rest.BeginSleeping(bedComponent, 6, 6); //Forces sleep
                        GameAudioManager.PlaySound(1352425194U, bedrollObject);
                        CameraFade.Fade(0, 1, 0);

                        GameManager.GetConditionComponent().AddHealthWithNoHudNotification(80, DamageSource.Sleeping);

                        MelonCoroutines.Start(WakeUp());
                    }
                }
            }
        } // Player wakes up and everything is re-enabled
        static System.Collections.IEnumerator WakeUp()
        {
            while (GameManager.GetRestComponent().IsSleeping())
            {
                yield return new WaitForSeconds(3f);

                GameManager.GetCameraEffects().HeadachePulse(3f);
                GameManager.GetPlayerManagerComponent().m_FreezeMovement = false;
                InterfaceManager.GetPanel<Panel_HUD>().Enable(true);
                HUDMessage.AddMessage(Localization.Get("GAMEPLAY_AnabioticsMessage"), 7f, true, true); //Message that appears after player wakes up

                //This destroys temporary bedroll right after player wakes up
                if (tempBedroll != null) 
                {
                    GearManager.DestroyGearObject(tempBedroll.gameObject);
                    tempBedroll = null;
                }
            }
        }
    }
}



