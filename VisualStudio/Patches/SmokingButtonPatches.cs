using StalkerAidsAndSupplementsMod.Afflictions;
using StalkerAidsAndSupplementsMod.Afflictions.Buffs;

namespace StalkerAidsAndSupplementsMod
{
    internal class SmokeButton
    {
        private static GameObject smokeButton;
        internal static GearItem Cigarette;
        internal static string SmokeText;

        private static string buttonTextKey = "GAMEPLAY_SmokeButton";
        internal static void InitializeItemDescriptionPage(ItemDescriptionPage itemDescriptionPage)
        {
            SmokeText = Localization.Get("GAMEPLAY_SmokeButton");

            GameObject equipButton = itemDescriptionPage.m_MouseButtonEquip;
            smokeButton = UnityEngine.Object.Instantiate<GameObject>(equipButton, equipButton.transform.parent, true);
            smokeButton.transform.Translate(0f, 0f, 0f);
            Utils.GetComponentInChildren<UILabel>(smokeButton);

            AddAction(smokeButton, new System.Action(OnSmoke));

            SetSmokeActive(false);
        }
        private static void AddAction(GameObject button, System.Action action)
        {
            Il2CppSystem.Collections.Generic.List<EventDelegate> placeHolderList = new Il2CppSystem.Collections.Generic.List<EventDelegate>();
            placeHolderList.Add(new EventDelegate(action));
            Utils.GetComponentInChildren<UIButton>(button).onClick = placeHolderList;
        }
        internal static void SetSmokeActive(bool active)
        {
            UILabel label = Utils.GetComponentInChildren<UILabel>(smokeButton);
            if (label != null)
            {
                label.text = Localization.Get(buttonTextKey);
            }
            NGUITools.SetActive(smokeButton, active);
        }
        internal static bool IsCigarette(string gearName)
        {
                if (gearName.Contains("Cigarette"))
                {
                    return true;
                }
            return false;
        }
        private static bool HasMatches()
        {
            Inventory inv = GameManager.GetInventoryComponent();
            if (inv == null) return false;
            bool hasLighterPlastic = inv.GearInInventory("GEAR_LighterPlastic", 1);
            bool hasLighterCT = inv.GearInInventory("GEAR_MetalLighter", 1);
            bool hasFirestriker = inv.GearInInventory("GEAR_Firestriker", 1);
            bool hasWoodMatches = inv.GearInInventory("GEAR_WoodMatches", 1);
            bool hasPackMatches = inv.GearInInventory("GEAR_PackMatches", 1);

            return hasLighterPlastic || hasLighterCT || hasFirestriker || hasWoodMatches || hasPackMatches;
        }
        private static void UseMatch()
        {
            if (GameManager.GetInventoryComponent().GearInInventory("GEAR_LighterPlastic", 1))
            {
                GearItem LighterPlastic = GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_LighterPlastic");
                if (LighterPlastic != null)
                {
                    LighterPlastic.Degrade(2.5f);
                }
            }
            else if (GameManager.GetInventoryComponent().GearInInventory("GEAR_MetalLighter", 1))
             {
                GearItem LighterCT = GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_MetalLighter");
                if (LighterCT != null)
                {
                    LighterCT.Degrade(0.5f);
                }
             }
            else if (GameManager.GetInventoryComponent().GearInInventory("GEAR_Firestriker", 1))
            {
                GearItem firestriker = GameManager.GetInventoryComponent().GetBestGearItemWithName("GEAR_Firestriker");
                if (firestriker != null)
                {
                    firestriker.Degrade(0.5f);
                }
            }
            else if (GameManager.GetInventoryComponent().GearInInventory("GEAR_WoodMatches", 1))
            {
                GameManager.GetInventoryComponent().RemoveGearFromInventory("GEAR_WoodMatches", 1);
            }
            else if (GameManager.GetInventoryComponent().GearInInventory("GEAR_PackMatches", 1))
            {
                GameManager.GetInventoryComponent().RemoveGearFromInventory("GEAR_PackMatches", 1);
            }
        }
        private static void OnSmoke()
        {
            var cigaretteItem = Cigarette;
            if (cigaretteItem == null) return;

            if (!HasMatches())
            {
                HUDMessage.AddMessage(Localization.Get("GAMEPLAY_NoMatches"));
                GameAudioManager.PlayGUIError();
                return;
            }

            tempCigarette = cigaretteItem;

            GameAudioManager.PlayGuiConfirm();
            InterfaceManager.GetPanel<Panel_GenericProgressBar>().Launch(Localization.Get("GAMEPLAY_SmokingProgressBar"), 5f, 0f, 0f,
                GetLightSound(), null, true, true, new System.Action<bool, bool, float>(OnSmokeFinished));
        }
        private static string GetLightSound()
        {
            if (GameManager.GetInventoryComponent().GearInInventory("GEAR_Firestriker", 1) 
                || GameManager.GetInventoryComponent().GearInInventory("GEAR_MetalLighter", 1) 
                || GameManager.GetInventoryComponent().GearInInventory("GEAR_LighterPlastic", 1))
            {
                return "Play_SndActionFireStrikerLight1"; 
            }
            else if (GameManager.GetInventoryComponent().GearInInventory("GEAR_WoodMatches", 1) 
                || GameManager.GetInventoryComponent().GearInInventory("GEAR_PackMatches", 1))
            {
                return "PLAY_SNDACTIONFIREMATCHLIGHT1";  
            }

            return "Play_MatchStrike";
        }
        private static GearItem tempCigarette;
        private static void OnSmokeFinished(bool success, bool playerCancel, float progress)
        {
            if (!success || playerCancel) return;

            UseMatch();

            if (tempCigarette != null && tempCigarette.m_StackableItem != null)
                tempCigarette.m_StackableItem.m_Units--;

            ApplyCigaretteEffects();
        }
        private static void ApplyCigaretteEffects()
         {
            SmokingAfflictionUtils.TrackCigaretteUsage();

                CigaretteBuff buff = new CigaretteBuff();
                buff.Start();
        }
    }
        [HarmonyPatch(typeof(Panel_Inventory), nameof(Panel_Inventory.Initialize))]
    internal class SmokeButtonInitialization
    {
        private static void Postfix(Panel_Inventory __instance)
        {
            SmokeButton.InitializeItemDescriptionPage(__instance.m_ItemDescriptionPage);
        }
    }
    [HarmonyPatch(typeof(ItemDescriptionPage), nameof(ItemDescriptionPage.UpdateGearItemDescription))]
    internal class UpdateSmokeButton
    {
        private static void Postfix(ItemDescriptionPage __instance, GearItem gi)
        {
            if (__instance != InterfaceManager.GetPanel<Panel_Inventory>()?.m_ItemDescriptionPage) return;

            SmokeButton.Cigarette = gi;

            if (gi != null && SmokeButton.IsCigarette(gi.name))
            {
                SmokeButton.SetSmokeActive(true);
            }
            else
            {
                SmokeButton.SetSmokeActive(false);
            }
        }
    }
}
