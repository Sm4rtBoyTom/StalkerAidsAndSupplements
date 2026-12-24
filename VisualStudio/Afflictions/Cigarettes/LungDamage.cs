using AfflictionComponent.Components;
using AfflictionComponent.Enums;
using AfflictionComponent.Interfaces;

namespace StalkerAidsAndSupplementsMod.Afflictions
{
    public class LungDamage : CustomAffliction, IInstance
    {
        public LungDamage() : base(
            name: Localization.Get("GAMEPLAY_LungDamageSevere"),
            causeText: Localization.Get("GAMEPLAY_LungDamageSevereCause"),
            description: Localization.Get("GAMEPLAY_LungDamageSevereDescription"),
            descriptionNoHeal: "",
            spriteName: "ico_injury_suffocation",
            location: AfflictionBodyArea.Chest)
        {
            AfflictionManager manager = AfflictionManager.GetAfflictionManagerInstance();
            if (manager == null) return;

            if (manager.HasAfflictionOfType(typeof(MinorLungDamage)))
            {
                MinorLungDamage risk = manager.GetAfflictionsOfType(typeof(MinorLungDamage)).FirstOrDefault() as MinorLungDamage;
                risk?.Cure();
            }
        }
        public InstanceType Type { get; set; } = InstanceType.Single;
        public override void OnUpdate() {}
        public void OnCure() {}
        public void OnFoundExistingInstance(CustomAffliction existingAffliction) {}
        public void CureSymptoms() {}
    }
}
