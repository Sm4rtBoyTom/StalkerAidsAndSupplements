
namespace StalkerAidsAndSupplementsMod
{
    internal class BloodLossTreatment : IAfflictionTreatment
    {
        public string Name => "BloodLoss";

        public AidRemedy Uses => AidRemedy.Bandage;

        public bool IsActive()
        {
            if (!Settings.instance.ExtendedAfflictionTreatment) return false;

            BloodLoss bloodLoss = GameManager.GetBloodLossComponent();
            return bloodLoss != null && bloodLoss.HasBloodLoss();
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
                    return new Dose { Instances = int.MaxValue };

                default:
                    return new Dose();
            }
        }

        public void Treat(AidType aid)
        {
            BloodLoss bloodLoss = GameManager.GetBloodLossComponent();
            if (bloodLoss == null) return;

            Dose dose = GetDose(aid);
            if (dose.IsEmpty) return;

            int cured = 0;
            while (cured < dose.Instances)
            {
                int before = bloodLoss.GetAfflictionsCount();
                if (before <= 0) break;

                bloodLoss.Cure();

                if (bloodLoss.GetAfflictionsCount() >= before) break;

                cured++;
            }
        }
    }
}