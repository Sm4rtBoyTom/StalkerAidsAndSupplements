using AfflictionComponent.Components;
using AfflictionComponent.Enums;
using AfflictionComponent.Interfaces;

namespace StalkerAidsAndSupplementsMod.Afflictions.Buffs
{
    public class CigaretteBuff : CustomAffliction, IDuration, IInstance, IBuff, IRemedies
    {
        public Tuple<string, int, int>[] RemedyItems { get; set; } = Array.Empty<Tuple<string, int, int>>();
        public Tuple<string, int, int>[] AltRemedyItems { get; set; } = Array.Empty<Tuple<string, int, int>>();

        public InstanceType Type { get; set; } = InstanceType.Single;

        public bool InstantHeal { get; set; } = true;
        public float Duration { get; set; } = Settings.instance.BuffDuration;
        public float EndTime { get; set; }

        public bool Buff { get; set; } = true;
        public bool BuffCold { get; set; } = false;
        public bool BuffFatigue { get; set; } = true;
        public bool BuffHunger { get; set; } = false;
        public bool BuffThirst { get; set; } = false;
        public bool BuffCondition { get; set; } = false;

        public static bool ShouldInterrupt;

        public CigaretteBuff() : 
            base(name: Localization.Get("GAMEPLAY_NicotineBuff"),
                 causeText: Localization.Get("GAMEPLAY_NicotineBuffCause"),
                 description: Localization.Get("GAMEPLAY_NicotineBuffDescription"),
                 descriptionNoHeal: null,
                 spriteName: "ico_injury_warmingUp",
                 location: AfflictionBodyArea.Head)
        {
        }
        public override void OnUpdate()
        {
            float minutesRemaining = ((IDuration)this).GetTimeRemaining();

            if (minutesRemaining <= 1f)
            {
                ShouldInterrupt = true;
            }
        }

        public void CureSymptoms() {}
        public void OnCure() {}
        public void OnFoundExistingInstance(CustomAffliction existingBuff)

        {
            if (existingBuff is CigaretteBuff buff)
            {
                buff.ResetAffliction(false);
            }
        }
    }
}
