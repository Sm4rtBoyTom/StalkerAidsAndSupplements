using AfflictionComponent.Components;
using AfflictionComponent.Enums;
using AfflictionComponent.Interfaces;

namespace StalkerAidsAndSupplementsMod.Afflictions
{
    internal class AddictionRisk : CustomAffliction, IInstance, IRiskPercentage, IRemedies
    {
        public InstanceType Type { get; set; } = InstanceType.Single;

        public Tuple<string, int, int>[] RemedyItems { get; set; } = Array.Empty<Tuple<string, int, int>>();
        public Tuple<string, int, int>[] AltRemedyItems { get; set; } = Array.Empty<Tuple<string, int, int>>();

        public bool Risk { get; set; } = true;
        public bool InstantHeal { get; set; } = true;

        private float riskPercent = 5f;

        public AddictionRisk() : base(
            name: Localization.Get("GAMEPLAY_NicotineRisk"),
            causeText: Localization.Get("GAMEPLAY_NicotineRiskCause"),
            description: Localization.Get("GAMEPLAY_NicotineRiskDescription"),
            descriptionNoHeal: "",
            spriteName: "ico_injury_eventEntity1",
            location: AfflictionBodyArea.Head)
        {
            SmokingDataManager.Instance?.ScheduleEvents("AddictionRisk");
        }

        public float GetRiskValue() => riskPercent;

        public override void OnUpdate()
        {
            UpdateRiskValue();
        }

        public void UpdateRiskValue()
        {
            riskPercent = SmokingDataManager.Cigarettes_Risk_Active * 5f;
            riskPercent = Mathf.Clamp(riskPercent, 5f, 100f);
        }

        public void OnFoundExistingInstance(CustomAffliction existingAffliction) { }

        public void CureSymptoms() { }

        public void OnCure()
        {
            SmokingDataManager.Instance?.OnAddictionRiskCured();
        }
    }
}