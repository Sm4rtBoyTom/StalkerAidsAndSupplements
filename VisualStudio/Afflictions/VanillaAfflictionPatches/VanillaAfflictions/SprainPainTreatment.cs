
namespace StalkerAidsAndSupplementsMod
{
    internal class SprainPainTreatment : IAfflictionTreatment
    {
        public string Name => "SprainPain";

        public AidRemedy Uses => AidRemedy.PainKiller;

        public bool IsActive()
        {
            if (!Settings.instance.ExtendedAfflictionTreatment) return false;

            SprainPain pain = GameManager.GetSprainPainComponent();
            return pain != null && pain.HasSprainPain();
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

                case AidType.Morphine:
                    return new Dose { Instances = int.MaxValue };

                case AidType.Ibuprofen:
                    return new Dose { Instances = 2 };

                default:
                    return new Dose();
            }
        }

        public void Treat(AidType aid)
        {
            SprainPain pain = GameManager.GetSprainPainComponent();
            if (pain == null) return;

            Dose dose = GetDose(aid);
            if (dose.IsEmpty) return;

            int cured = 0;
            while (cured < dose.Instances)
            {
                int before = pain.GetAfflictionsCount();
                if (before <= 0) break;

                pain.Cure();

                if (pain.GetAfflictionsCount() >= before) break;

                cured++;
            }
        }
    }
}