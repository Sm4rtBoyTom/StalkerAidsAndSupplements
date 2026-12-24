using ModSettings;

namespace StalkerAidsAndSupplementsMod
{
    internal class Settings : JsonModSettings
    {
        internal static Settings instance = new Settings();

        [Name("Nicotine Boost Duration")]
        [Description("Adjust the duration of Nicotine Boost Buff. Default: 3 Hours. [Requires scene reload.]")]
        [Slider(2, 8, 13)]
        public float BuffDuration = 3f;

        [Name("Enable Infection risk changes")]
        [Description("Mostly for mod compatibility, reverts back to vanilla Infection risk/Affliction behaviour. Enabled by default. [Requires scene reload.]")]
        public bool EnableInfection = true;

        [Name("Enable Energy Drink changes")]
        [Description("Enables/Disables overhauled Energy Drink behaviour. Enabled by default. [Requires scene reload.]")]
        public bool EnableEnergyDrink = true;

        [Name("Extended Affliction Treatment Options")]
        [Description("Enables/Disables extended treatment options for First-Aid Kit, Morphine, Burdock Dressing and Ibuprofen. Disabled by Default [Requires scene reload.]")]
        public bool ExtendedAfflictionTreatment = false;

        [Section("Reset Settings")]

        [Name("Reset to Default Settings")]
        [Description("Resets all settings to default. [Requires scene reload.]")]
        public bool ResetSettings = false;

        protected override void OnConfirm()
        {
            ApplyReset();
            base.OnConfirm();
            instance.ResetSettings = false;
            instance.RefreshGUI();
        }
        public static void ApplyReset()
        {
            if(instance.ResetSettings == true) 
            {
                instance.EnableInfection = true;
                instance.EnableEnergyDrink = true;
                instance.BuffDuration = 3f;
                instance.ExtendedAfflictionTreatment = false;
                instance.RefreshGUI();
            }
        }
    }
}