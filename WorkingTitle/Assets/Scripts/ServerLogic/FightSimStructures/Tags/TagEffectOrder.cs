using System.Collections.Generic;

public static class TagEffectOrder
{
    public static readonly Dictionary<TagActivationTiming, List<MonsterCard.Tag>> TagPriorityByTiming = new()
    {
        {
            TagActivationTiming.OnDamageCalculationDefender,
            new List<MonsterCard.Tag>
            {
                MonsterCard.Tag.Spellproof,
                MonsterCard.Tag.Evasive,
                MonsterCard.Tag.Slippery,
                MonsterCard.Tag.Shield,
                MonsterCard.Tag.Nestled,
                MonsterCard.Tag.Thorns
            }
        },
        {
            TagActivationTiming.OnDamageCalculationAttacker,
            new List<MonsterCard.Tag>
            {
                MonsterCard.Tag.Cleave,
                MonsterCard.Tag.Overkill,
            }
        },
        {
            TagActivationTiming.OnDamageSurvived,
            new List<MonsterCard.Tag>
            {
                MonsterCard.Tag.Enrage,
            }
        },

        // Add other timings if needed
    };
}