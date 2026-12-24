using AfflictionComponent.Components;
using AfflictionComponent.Enums;
using AfflictionComponent.Interfaces;

namespace StalkerAidsAndSupplementsMod.Afflictions
{
    public class NicotineAddiction : CustomAffliction, IInstance, IRemedies, IDuration
    {
        public InstanceType Type { get; set; } = InstanceType.Single;

        public Tuple<string, int, int>[] RemedyItems { get; set; } = Array.Empty<Tuple<string, int, int>>();
        public Tuple<string, int, int>[] AltRemedyItems { get; set; } = Array.Empty<Tuple<string, int, int>>();

        public bool InstantHeal { get; set; } = true;

        public float Duration { get; set; } = 336f;
        public float EndTime { get; set; }

        public NicotineAddiction() : base(
            name: Localization.Get("GAMEPLAY_NicotineAddiction"),
            causeText: Localization.Get("GAMEPLAY_NicotineAddictionCause"),
            description: Localization.Get("GAMEPLAY_NicotineAddictionDescription"),
            descriptionNoHeal: "",
            spriteName: "ico_injury_UnsettledSleep",
            location: AfflictionBodyArea.Head)
        {
            SmokingDataManager.Instance?.ScheduleEvents("NicotineAddiction");
        }

        public override void OnUpdate() { }

        public void OnFoundExistingInstance(CustomAffliction existingAffliction) { }

        public void CureSymptoms() { }

        public void OnCure()
        {
            SmokingDataManager.Instance?.OnNicotineAddictionCured();
        }
    }
}