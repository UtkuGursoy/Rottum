using UnityEngine;
using System.Collections.Generic;


[CreateAssetMenu(fileName = "New Monster Card", menuName = "Card/Monster")]

public class MonsterCard : CardBase {
    public int attack;
    public int health;
    public List<Tag> tags;

    public enum Tag
    {
        Stinky,
        Cooperative,
        Shield,
        Shield2,
        ExtraSwing,
        Rampager,
        SingleStrike,
        Insightful,
        Lockout,
        Ambush,
        Evasive,
        Overkill,
        Cleave,
        Enrage,
        Sanctuary,
        Overstuffed,
        Spellslinger,
        Recycler,
        Rally,
        Season,
        Deathburst,
        Nestled,
        Thorns,
        Regrowth,
        Harbinger,
        Hexlock,
        Calculated,
        Challenger,
        Hollowpath,
        LeftHanded,
        RightHanded,
        Nucleus,
        Assassin,
        SoloStrider,
        FullHouse,
        Swarmer,
        Normal,
        OpenLeft,
        OpenRight,
        Slippery,
        Researcher,
        Nostalgia,
        Conscriptor,
        Spellproof,

    }
}