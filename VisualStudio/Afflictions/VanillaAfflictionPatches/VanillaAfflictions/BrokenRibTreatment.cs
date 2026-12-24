using Random = UnityEngine.Random;

namespace StalkerAidsAndSupplementsMod
{
    internal class BrokenRibTreatment : IAfflictionTreatment
    {
        public string Name => "BrokenRib";

        public AidRemedy Uses => AidRemedy.PainKiller | AidRemedy.Bandage;

        public bool IsActive()
        {
            if (!Settings.instance.ExtendedAfflictionTreatment) return false;

            BrokenRib rib = GameManager.GetBrokenRibComponent();
            return rib != null && rib.HasBrokenRib();
        }

        //------------------------------------------------------------------
        //  Amounts and rest reduction — tuned for ribs only.
        //  Rest values are a fraction of the remaining rest on the instance.
        //------------------------------------------------------------------

        private struct Dose
        {
            public int PainKillers;
            public int Bandages;
            public float RestMin;
            public float RestMax;
        }

        private static Dose GetDose(AidType aid)
        {
            switch (aid)
            {
                case AidType.FirstAidKit:
                    return new Dose { PainKillers = 4, Bandages = 2, RestMin = 0.10f, RestMax = 0.15f };

                case AidType.Morphine:
                    return new Dose { PainKillers = 4, Bandages = 0, RestMin = 0.05f, RestMax = 0.10f };

                case AidType.Ibuprofen:
                    return new Dose { PainKillers = 4, Bandages = 0, RestMin = 0, RestMax = 0.015f };

                default:
                    return new Dose();
            }
        }

        public void Treat(AidType aid)
        {
            BrokenRib rib = GameManager.GetBrokenRibComponent();
            if (rib == null) return;

            Dose dose = GetDose(aid);
            if (dose.PainKillers <= 0 && dose.Bandages <= 0) return;

            bool found = AfflictionUtils.FindWorstTreatable(
                i => (dose.PainKillers > 0 && rib.RequiresPainKiller(i))
                  || (dose.Bandages > 0 && rib.RequiresBandage(i)),
                i => rib.GetRestAmountRemaining(i),
                out int target);

            if (!found) return;

            if (dose.PainKillers > 0 && rib.RequiresPainKiller(target))
            {
                int give = AfflictionUtils.Spend(rib.GetRequiredPainKiller(target), dose.PainKillers);
                if (give > 0) rib.TakePainKillers(target, give);
            }

            if (dose.Bandages > 0 && rib.RequiresBandage(target))
            {
                int give = AfflictionUtils.Spend(rib.GetRequiredBandages(target), dose.Bandages);
                if (give > 0) rib.ApplyBandage(target, give);
            }

            float remaining = rib.GetRestAmountRemaining(target);
            if (remaining <= 0f) return;

            float factor = Random.Range(dose.RestMin, dose.RestMax);
            if (factor > 0f) rib.AddRest(remaining * factor);
        }
    }
}
