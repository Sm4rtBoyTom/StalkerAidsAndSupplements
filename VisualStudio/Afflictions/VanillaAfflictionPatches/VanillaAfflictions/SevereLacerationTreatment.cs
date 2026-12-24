
namespace StalkerAidsAndSupplementsMod
{
    //======================================================================
    //  SEVERE LACERATIONS — raises the condition cap.
    //
    //  The cap is reset by something on scene change. Rather than guess
    //  which call does it, the target is enforced from Update(), which
    //  runs after whatever the resetter is.
    //======================================================================

    internal class SevereLacerationTreatment : IAfflictionTreatment
    {
        public string Name => "SevereLaceration";

        public AidRemedy Uses => AidRemedy.PainKiller;

        private const float MaxConditionCap = 65f;

        private static float s_TargetCap;

        public bool IsActive()
        {
            if (!Settings.instance.ExtendedAfflictionTreatment) return false;

            SevereLacerations lacerations = GameManager.GetSevereLacerations();
            return lacerations != null && lacerations.HasAffliction();
        }

        private struct Dose
        {
            public float Condition;

            public bool IsEmpty => Condition <= 0f;
        }

        private static Dose GetDose(AidType aid)
        {
            switch (aid)
            {
                case AidType.FirstAidKit:
                    return new Dose { Condition = 15f };

                case AidType.Morphine:
                    return new Dose { Condition = 5f };

                default:
                    return new Dose();
            }
        }

        public void Treat(AidType aid)
        {
            SevereLacerations lacerations = GameManager.GetSevereLacerations();
            if (lacerations == null) return;

            Dose dose = GetDose(aid);
            if (dose.IsEmpty) return;

            float current = lacerations.ConditionCap;
            if (current >= MaxConditionCap) return;

            float target = current + dose.Condition;
            if (target > MaxConditionCap) target = MaxConditionCap;

            if (target <= s_TargetCap) return;

            s_TargetCap = target;
            lacerations.m_ConditionCap = target;
        }

        //------------------------------------------------------------------
        //  Enforcement. Only ever raises, never lowers.
        //------------------------------------------------------------------

        [HarmonyPatch(typeof(SevereLacerations), nameof(SevereLacerations.Update))]
        private static class EnforceConditionCap
        {
            private static void Postfix(SevereLacerations __instance)
            {
                if (__instance == null) return;

                if (!__instance.HasAffliction())
                {
                    s_TargetCap = 0f;
                    return;
                }
                if (s_TargetCap <= 0f) return;
                if (__instance.m_ConditionCap >= s_TargetCap) return;

                __instance.m_ConditionCap = s_TargetCap;
            }
        }
    }
}