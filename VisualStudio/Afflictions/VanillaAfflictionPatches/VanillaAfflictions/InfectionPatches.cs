using Random = UnityEngine.Random;

namespace StalkerAidsAndSupplementsMod
{
    internal class InfectionPatches
    {
        internal static int InfectionChance;

        [HarmonyPatch(typeof(InfectionRisk), nameof(InfectionRisk.Start))] //Tweaks to both Infection risk and Infection Affliction to make them more deadly
        private static class InfectionRiskPatch
        {
            private static void Postfix(InfectionRisk __instance)
            {
                if (!Settings.instance.EnableInfection) return;
                if (__instance == null) return;

                InfectionChance = Random.Range(25, 90);

                __instance.m_InfectionBaseChance = InfectionChance;
                __instance.m_InfectionChanceIncreasePerHour = 25;
                __instance.m_InfectionMaxChance = 100;
                __instance.m_InfectionChanceAntisepticReduction = 80;
                __instance.m_InfectionRollMaxHours = 16;
                __instance.m_InfectionRollMinHours = 4;
            }
        }
        [HarmonyPatch(typeof(Infection), nameof(Infection.Start))]
        private static class InfectionPatch
        {
            private static void Postfix(Infection __instance)
            {
                if (!Settings.instance.EnableInfection) return;
                if (__instance == null) return;

                __instance.m_HPDrainPerHour = 3.5f;
                __instance.m_FatigueIncreasePerHour = 15;
                __instance.m_NumHoursRestForCure = 36;
            }
        }
    }

    internal class InfectionRiskTreatment : IAfflictionTreatment
    {
        public string Name => "InfectionRisk";

        public AidRemedy Uses => AidRemedy.Antiseptic;

        public bool IsActive()
        {
            if (!Settings.instance.ExtendedAfflictionTreatment) return false;

            InfectionRisk infection = GameManager.GetInfectionRiskComponent();
            return infection != null && infection.HasInfectionRisk();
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

                case AidType.NaturalBandage:
                    return new Dose { Instances = 1 };

                default:
                    return new Dose();
            }
        }

        public void Treat(AidType aid)
        {
            InfectionRisk infection = GameManager.GetInfectionRiskComponent();
            if (infection == null) return;

            Dose dose = GetDose(aid);
            if (dose.IsEmpty) return;

            int cured = 0;
            while (cured < dose.Instances)
            {
                int before = infection.GetAfflictionsCount();
                if (before <= 0) break;

                infection.Cure();

                if (infection.GetAfflictionsCount() >= before) break;

                cured++;
            }
        }
    }
}