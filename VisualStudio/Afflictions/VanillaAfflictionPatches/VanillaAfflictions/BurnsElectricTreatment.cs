
namespace StalkerAidsAndSupplementsMod
{
    internal class BurnsElectricTreatment : IAfflictionTreatment
    {
        public string Name => "BurnsElectric";

        public AidRemedy Uses => AidRemedy.Bandage;

        public bool IsActive()
        {
            if (!Settings.instance.ExtendedAfflictionTreatment) return false;

            BurnsElectric burnElectric = GameManager.GetBurnsElectricComponent();
            return burnElectric != null && burnElectric.HasBurnsElectric();
        }

        private struct Dose
        {
            public int Instances;

            public bool IsEmpty => Instances <= 0;
        }

        private static Dose GetDose(AidType aid)
        {
            switch (aid)
            {
                case AidType.FirstAidKit:
                    return new Dose { Instances = 1 };

                default:
                    return new Dose();
            }
        }

        public void Treat(AidType aid)
        {
            BurnsElectric burnsElectric = GameManager.GetBurnsElectricComponent();
            if (burnsElectric == null) return;

            Dose dose = GetDose(aid);
            if (dose.IsEmpty) return;

            int cured = 0;
            while (cured < dose.Instances)
            {
                burnsElectric.ApplyBandage();
                burnsElectric.TakePainKillers();
                cured++;
            }
        }
    }
}