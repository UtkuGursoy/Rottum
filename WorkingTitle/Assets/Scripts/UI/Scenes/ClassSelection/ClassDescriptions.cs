using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ClassDescriptions
{
    public static readonly Dictionary<CardBase.CardClass, string> Base = new()
    {
        { CardBase.CardClass.Paladin,     "Paladin is a holy warrior that defends allies with divine might." },
        { CardBase.CardClass.RockandRoll, "Rock & Roll is loud, fast, and shreds through enemies with raw power." },
        { CardBase.CardClass.Rogue,       "Rogue is a stealthy class that focuses on precise lethal strikes." },
        { CardBase.CardClass.Wizard,      "Wizard bends the elements to cast spells that twist reality." },
        { CardBase.CardClass.Trash,       "Trash wields discarded junk as weapons, surprising enemies with creativity." },
        { CardBase.CardClass.Zoologist,   "Zoologist calls upon beasts great and small to fight at their side." },
        { CardBase.CardClass.Chef,        "Chef cooks up both savory dishes and explosive traps in the heat of battle." },
        { CardBase.CardClass.Botanist,    "Botanist grows deadly plants that entangle and poison foes." }
    };

    public static string GetFullDescription(CardBase.CardClass cls, IList<string> tagHexes)
    {
        Base.TryGetValue(cls, out var baseText);
        var tags = ClassTags.GetStringTagsByClass(cls);
        var colored = tags
            .Zip(tagHexes, (tag, hex) => $"<color={hex}>{tag}</color>")
            .ToList();
        var tagsText = FormatTagList(colored);
        return $"{baseText} Its tags are {tagsText}.";
    }

    static string FormatTagList(IList<string> items)
    {
        if (items.Count == 0) return "";
        if (items.Count == 1) return items[0];
        if (items.Count == 2) return $"{items[0]} and {items[1]}";
        var allButLast = string.Join(", ", items.Take(items.Count - 1));
        return $"{allButLast} and {items.Last()}";
    }
}

public static class ColorManager
{
    public static readonly Dictionary<CardBase.CardClass, string> ClassColors = new()
    {
        { CardBase.CardClass.Rogue,       "#0f0f0d" },
        { CardBase.CardClass.Paladin,     "#cc8e35" },
        { CardBase.CardClass.Wizard,      "#2c2c54" },
        { CardBase.CardClass.Zoologist,   "#65452c" },
        { CardBase.CardClass.Chef,        "#ffffff" },
        { CardBase.CardClass.Trash,       "#4e873e" },
        { CardBase.CardClass.RockandRoll, "#e34e38" },
        { CardBase.CardClass.Botanist,    "#6eb030" }
    };

    public static readonly Dictionary<CardBase.CardClass, string> ClassDescriptionTextColor = new()
    {
        { CardBase.CardClass.Rogue,       "#ffffff" },
        { CardBase.CardClass.Paladin,     "#ffffff" },
        { CardBase.CardClass.Wizard,      "#ffffff" },
        { CardBase.CardClass.Zoologist,   "#ffffff" },
        { CardBase.CardClass.Chef,        "#000000" },
        { CardBase.CardClass.Trash,       "#ffffff" },
        { CardBase.CardClass.RockandRoll, "#ffffff" },
        { CardBase.CardClass.Botanist,    "#ffffff" }
    };

    public static readonly List<string> TagColors = new()
    {
        "#FF0000", // Red
        "#FFA500", // Orange
        "#FFFF00", // Yellow
        "#008000", // Green
        "#00FFFF", // Cyan
        "#0000FF", // Blue
        "#800080", // Purple
        "#FFC0CB", // Pink
        "#FF1493", // DeepPink
        "#ADFF2F", // GreenYellow
        "#7FFF00", // Chartreuse
        "#00FA9A", // MediumSpringGreen
        "#1E90FF", // DodgerBlue
        "#8A2BE2", // BlueViolet
        "#FF4500", // OrangeRed
        "#FFD700", // Gold
        "#40E0D0", // Turquoise
        "#EE82EE", // Violet
        "#DC143C", // Crimson
        "#00CED1"  // DarkTurquoise
    };

    static float Distance(Color a, Color b)
        => Mathf.Pow(a.r - b.r, 2)
         + Mathf.Pow(a.g - b.g, 2)
         + Mathf.Pow(a.b - b.b, 2);

    public static List<string> GetClosestTagColors(CardBase.CardClass cls, int count)
    {
        if (!ClassColors.TryGetValue(cls, out var hexBg)
         || !ColorUtility.TryParseHtmlString(hexBg, out var bg))
            return TagColors.Take(count).ToList();

        return TagColors
            .Select(hex => (hex, parsed: ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.black))
            .Select(t => (t.hex, dist: Distance(t.parsed, bg)))
            .OrderBy(t => t.dist)
            .Take(count)
            .Select(t => t.hex)
            .ToList();
    }
    
    public static string GetTagColor(MonsterCard.Tag tag)
    {
        int idx = (int)tag % TagColors.Count;
        return TagColors[idx];
    }
}
