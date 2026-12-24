
namespace StalkerAidsAndSupplementsMod
{
    internal enum AidType
    {
        None,
        FirstAidKit,
        Morphine,
        Ibuprofen,
        NaturalBandage
    }

    // What an item is good for. No amounts — those belong to the affliction.
    [Flags]
    internal enum AidRemedy
    {
        None       = 0,
        PainKiller = 1 << 0,
        Bandage    = 1 << 1,
        Antiseptic = 1 << 2
    }

    internal static class AidCatalog
    {
        public static AidType FromName(string name)
        {
            switch (name)
            {
                case "GEAR_FirstAidKitPainkiller": return AidType.FirstAidKit;
                case "GEAR_PainkillerMorphineVial": return AidType.Morphine;
                case "GEAR_PainkillerIbuprofen": return AidType.Ibuprofen;
                case "GEAR_NaturalBandage": return AidType.NaturalBandage;
                default: return AidType.None;
            }
        }

        public static AidRemedy GetRemedies(AidType type)
        {
            switch (type)
            {
                case AidType.FirstAidKit:
                    return AidRemedy.PainKiller | AidRemedy.Bandage | AidRemedy.Antiseptic;

                case AidType.Morphine:
                    return AidRemedy.PainKiller;

                case AidType.Ibuprofen:
                    return AidRemedy.PainKiller;

                case AidType.NaturalBandage:
                    return AidRemedy.Bandage| AidRemedy.Antiseptic;

                default:
                    return AidRemedy.None;
            }
        }
    }

    internal class AfflictionCuringPatches
    {
        private static readonly IAfflictionTreatment[] Treatments =
        {
            new BrokenRibTreatment(),
            new SevereLacerationTreatment(),
            new BloodLossTreatment(),
            new InfectionRiskTreatment(),
            new BurnsElectricTreatment(),
            new BurnsTreatment(),
            new SprainAnkleTreatment(),
            new SprainWristTreatment(),
            new SprainPainTreatment()
        };

        [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.FirstAidConsumed))]
        private static class UsedFirstAidItem
        {
            private static void Postfix(PlayerManager __instance, GearItem gi)
            {
                if (__instance == null || gi == null) return;

                AidType aid = AidCatalog.FromName(gi.name);
                if (aid == AidType.None) return;

                ApplyAid(aid);
            }
        }

        internal static void ApplyAid(AidType aid)
        {
            AidRemedy remedies = AidCatalog.GetRemedies(aid);
            if (remedies == AidRemedy.None) return;

            foreach (IAfflictionTreatment treatment in Treatments)
            {
                if ((treatment.Uses & remedies) == AidRemedy.None) continue;

                try
                {
                    if (treatment.IsActive()) treatment.Treat(aid);
                }
                catch (Exception e)
                {
                    MelonLogger.Warning($"[{treatment.Name}] treatment failed: {e.Message}");
                }
            }
        }
    }
}
