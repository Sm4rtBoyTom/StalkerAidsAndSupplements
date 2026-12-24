
namespace StalkerAidsAndSupplementsMod
{
    internal class SprainAnkleTreatment : IAfflictionTreatment
    {
        public string Name => "SprainAnkle";

        public AidRemedy Uses => AidRemedy.Bandage;

        public bool IsActive()
        {
            if (!Settings.instance.ExtendedAfflictionTreatment) return false;

            SprainedAnkle sprain = GameManager.GetSprainedAnkleComponent();
            return sprain != null && sprain.HasSprainedAnkle();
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
            SprainedAnkle sprain = GameManager.GetSprainedAnkleComponent();
            if (sprain == null) return;

            Dose dose = GetDose(aid);
            if (dose.IsEmpty) return;

            int cured = 0;
            while (cured < dose.Instances)
            {
                int before = sprain.GetAfflictionsCount();
                if (before <= 0) break;

                sprain.Cure();

                if (sprain.GetAfflictionsCount() >= before) break;

                cured++;
            }
        }
    }
}