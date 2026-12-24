using AfflictionComponent.Components;
using AfflictionComponent.Enums;
using AfflictionComponent.Interfaces;

namespace StalkerAidsAndSupplementsMod.Afflictions
{
    public class MinorLungDamage : CustomAffliction, IInstance
    {
        public InstanceType Type { get; set; } = InstanceType.Single;

        public MinorLungDamage() : base(
            name: Localization.Get("GAMEPLAY_LungDamageMinor"),
            causeText: Localization.Get("GAMEPLAY_LungDamageMinorCause"),
            description: Localization.Get("GAMEPLAY_LungDamageMinorDescription"),
            descriptionNoHeal: "",
            spriteName: "ico_injury_suffocation",
            location: AfflictionBodyArea.Chest)
        {
        }
        
        public override void OnUpdate() { }
        public void OnCure() { }
        public void OnFoundExistingInstance(CustomAffliction existingAffliction) { }
        public void CureSymptoms() { }
    }
}
