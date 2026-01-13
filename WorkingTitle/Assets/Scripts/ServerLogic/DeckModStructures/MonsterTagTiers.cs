using System.Collections.Generic;

public static class MonsterTagTiers
{
    public static (List<MonsterCard.Tag> Tier1Tags, List<MonsterCard.Tag> Tier2Tags, List<MonsterCard.Tag> Tier3Tags, List<MonsterCard.Tag> Tier4Tags) GetTieredTags()
    {
        var Tier1Tags = new List<MonsterCard.Tag>
        {
            MonsterCard.Tag.Assassin,
            MonsterCard.Tag.Shield2
        };

        var Tier2Tags = new List<MonsterCard.Tag>
        {
            MonsterCard.Tag.Conscriptor,
            MonsterCard.Tag.Ambush,
            MonsterCard.Tag.Shield,
            MonsterCard.Tag.Recycler,
            MonsterCard.Tag.Nostalgia
        };

        var Tier3Tags = new List<MonsterCard.Tag>
        {
            MonsterCard.Tag.Slippery,
            MonsterCard.Tag.Spellslinger,
            MonsterCard.Tag.Researcher,
            MonsterCard.Tag.Rampager,
            MonsterCard.Tag.Harbinger,
            MonsterCard.Tag.Regrowth,
            MonsterCard.Tag.Deathburst,
            MonsterCard.Tag.Season,
            MonsterCard.Tag.Hexlock,
            MonsterCard.Tag.Thorns,
            MonsterCard.Tag.ExtraSwing,
            MonsterCard.Tag.Insightful
        };

        var Tier4Tags = new List<MonsterCard.Tag>
        {
            MonsterCard.Tag.Stinky,
            MonsterCard.Tag.Cooperative,
            MonsterCard.Tag.Normal,
            MonsterCard.Tag.Nestled,
            MonsterCard.Tag.Sanctuary,
            MonsterCard.Tag.Evasive,
            MonsterCard.Tag.Challenger,
            MonsterCard.Tag.Spellproof,
            MonsterCard.Tag.RightHanded,
            MonsterCard.Tag.Nucleus,
            MonsterCard.Tag.LeftHanded,
            MonsterCard.Tag.Enrage,
            MonsterCard.Tag.Cleave,
            MonsterCard.Tag.Swarmer,
            MonsterCard.Tag.OpenLeft,
            MonsterCard.Tag.Calculated,
            MonsterCard.Tag.Hollowpath,
            MonsterCard.Tag.Overstuffed,
            MonsterCard.Tag.OpenRight,
            MonsterCard.Tag.FullHouse,
            MonsterCard.Tag.SoloStrider,
            MonsterCard.Tag.Overkill,
            MonsterCard.Tag.Rally
        };

        return (Tier1Tags, Tier2Tags, Tier3Tags, Tier4Tags);
    }
}
