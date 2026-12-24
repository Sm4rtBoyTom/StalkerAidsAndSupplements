
namespace StalkerAidsAndSupplementsMod
{
    internal class BurnsTreatment : IAfflictionTreatment
    {
        public string Name => "Burns";

        public AidRemedy Uses => AidRemedy.Bandage;

        public bool IsActive()
        {
            if (!Settings.instance.ExtendedAfflictionTreatment) return false;

            Burns burn = GameManager.GetBurnsComponent();
            return burn != null && burn.HasBurns();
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
            Burns burn = GameManager.GetBurnsComponent();
            if (burn == null) return;

            Dose dose = GetDose(aid);
            if (dose.IsEmpty) return;

            int cured = 0;
            while (cured < dose.Instances)
            {
                burn.ApplyBandage();
                burn.TakePainKillers();
                cured++;
            }
        }
    }
}