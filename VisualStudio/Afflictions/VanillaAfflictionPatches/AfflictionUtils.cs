
namespace StalkerAidsAndSupplementsMod
{
    //======================================================================
    //  The seam every affliction implements.
    //======================================================================

    internal interface IAfflictionTreatment
    {
        /// <summary>Used for logging only.</summary>
        string Name { get; }

        /// <summary>Which remedies this affliction can actually make use of.</summary>
        AidRemedy Uses { get; }

        /// <summary>True when the player currently has this affliction.</summary>
        bool IsActive();

        /// <summary>Apply one use of the given item. Amounts live in the affliction.</summary>
        void Treat(AidType aid);
    }

    //======================================================================
    //  Shared helpers. Anything an affliction file needs comes from here.
    //======================================================================

    internal static class AfflictionUtils
    {
        /// <summary>
        /// Default upper bound when probing instance-indexed afflictions.
        /// Override per affliction if one of them can exceed this.
        /// </summary>
        public const int DefaultMaxInstances = 28;

        /// <summary>
        /// Probe loop for instance-indexed afflictions. Pass the affliction's own
        /// "does instance i need treating" and "how much is left on instance i".
        /// Returns the worst instance this item can help with.
        /// </summary>
        public static bool FindWorstTreatable(
            Func<int, bool> canTreat,
            Func<int, float> getRemaining,
            out int index,
            int maxInstances = DefaultMaxInstances)
        {
            index = -1;
            float worst = -1f;

            for (int i = 0; i < maxInstances; i++)
            {
                bool ok;
                float remaining;

                try
                {
                    ok = canTreat(i);
                    remaining = getRemaining(i);
                }
                catch
                {
                    break; // past the end of the list
                }

                if (!ok) continue;
                if (remaining <= worst) continue;

                worst = remaining;
                index = i;
            }

            return index >= 0;
        }

        /// <summary>How much of a resource to actually hand over.</summary>
        public static int Spend(int required, int available)
        {
            if (required <= 0 || available <= 0) return 0;
            return required < available ? required : available;
        }
    }
}
