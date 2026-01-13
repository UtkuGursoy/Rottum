using System.Collections.Generic;
using System.Linq;

public static class ClassTags
{
    public static readonly Dictionary<CardBase.CardClass, List<MonsterCard.Tag>> TagsByClass = new()
    {
        { CardBase.CardClass.Paladin,      new List<MonsterCard.Tag> { MonsterCard.Tag.Cooperative, MonsterCard.Tag.Shield2,      MonsterCard.Tag.Shield        } },
        { CardBase.CardClass.RockandRoll,  new List<MonsterCard.Tag> { MonsterCard.Tag.Cleave,      MonsterCard.Tag.Overkill,     MonsterCard.Tag.LeftHanded,  MonsterCard.Tag.RightHanded } },
        { CardBase.CardClass.Rogue,        new List<MonsterCard.Tag> { MonsterCard.Tag.Evasive,     MonsterCard.Tag.Ambush,       MonsterCard.Tag.Assassin     } },
        { CardBase.CardClass.Wizard,       new List<MonsterCard.Tag> { MonsterCard.Tag.Insightful,  MonsterCard.Tag.Spellslinger, MonsterCard.Tag.Lockout      } },
        { CardBase.CardClass.Trash,        new List<MonsterCard.Tag> { MonsterCard.Tag.Recycler,    MonsterCard.Tag.Stinky,       MonsterCard.Tag.Slippery     } },
        { CardBase.CardClass.Zoologist,    new List<MonsterCard.Tag> { MonsterCard.Tag.Rally,       MonsterCard.Tag.Nestled,      MonsterCard.Tag.Enrage       } },
        { CardBase.CardClass.Chef,         new List<MonsterCard.Tag> { MonsterCard.Tag.Season,      MonsterCard.Tag.Overstuffed,  MonsterCard.Tag.Deathburst   } },
        { CardBase.CardClass.Botanist,     new List<MonsterCard.Tag> { MonsterCard.Tag.Regrowth,    MonsterCard.Tag.Thorns,       MonsterCard.Tag.Sanctuary    } }
    };

    public static List<string> GetStringTagsByClass(CardBase.CardClass cardClass)
    {
        if (TagsByClass.TryGetValue(cardClass, out var tagEnums))
            return tagEnums.Select(t => t.ToString()).ToList();

        return new List<string>();
    }
}
