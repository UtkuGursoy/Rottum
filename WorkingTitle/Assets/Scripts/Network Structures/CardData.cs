using System;
using Unity.Collections;
using Unity.Netcode;
using System.Collections.Generic;

[Serializable]
public struct CardData : INetworkSerializable, IEquatable<CardData>
{
    public FixedString64Bytes instanceID;
    public FixedString64Bytes cardName;
    public CardBase.CardClass cardClass; // enum
    public CardBase.CardType cardType;

    public int imgID;

    public CardEditability editability;
    public CardCategory internalCategory;

    public int attack;
    public int health;

    public int original_attack;

    public int original_health;
    // Fixed-size array workaround: max 5 tags
    public int monsterTagCount;
    public MonsterCard.Tag monsterTag0;
    public MonsterCard.Tag monsterTag1;
    public MonsterCard.Tag monsterTag2;
    public MonsterCard.Tag monsterTag3;
    public MonsterCard.Tag monsterTag4;

    public FixedString128Bytes spellText;
    public int spellEffectCount;
    public SpellCard.SpellEffect spellEffect0;
    public SpellCard.SpellEffect spellEffect1;
    public SpellCard.SpellEffect spellEffect2;
    public SpellCard.SpellEffect spellEffect3;
    public SpellCard.SpellEffect spellEffect4; // enum

    public int spellNumberCount;
    public int spellNumber0;
    public int spellNumber1;
    public int spellNumber2;
    public int spellNumber3;
    public int spellNumber4;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref instanceID);
        serializer.SerializeValue(ref cardName);
        serializer.SerializeValue(ref cardClass);
        serializer.SerializeValue(ref cardType);
        serializer.SerializeValue(ref imgID);
        serializer.SerializeValue(ref editability);
        serializer.SerializeValue(ref attack);
        serializer.SerializeValue(ref health);
        serializer.SerializeValue(ref original_attack);
        serializer.SerializeValue(ref original_health);
        serializer.SerializeValue(ref internalCategory);

        //ASK Connor: Can we loop through SerializeValue? 
        serializer.SerializeValue(ref monsterTagCount);
        serializer.SerializeValue(ref monsterTag0);
        serializer.SerializeValue(ref monsterTag1);
        serializer.SerializeValue(ref monsterTag2);
        serializer.SerializeValue(ref monsterTag3);
        serializer.SerializeValue(ref monsterTag4);

        serializer.SerializeValue(ref spellText);

        serializer.SerializeValue(ref spellEffectCount);
        serializer.SerializeValue(ref spellEffect0);
        serializer.SerializeValue(ref spellEffect1);
        serializer.SerializeValue(ref spellEffect2);
        serializer.SerializeValue(ref spellEffect3);
        serializer.SerializeValue(ref spellEffect4);

        serializer.SerializeValue(ref spellNumberCount);
        serializer.SerializeValue(ref spellNumber0);
        serializer.SerializeValue(ref spellNumber1);
        serializer.SerializeValue(ref spellNumber2);
        serializer.SerializeValue(ref spellNumber3);
        serializer.SerializeValue(ref spellNumber4);
    }


    public bool Equals(CardData other)
    {
        return instanceID == other.instanceID;
    }

    public override bool Equals(object obj)
    {
        return obj is CardData other && Equals(other);
    }

    public override int GetHashCode()
    {
        return instanceID.GetHashCode();
    }

    public static bool operator ==(CardData left, CardData right) => left.Equals(right);
    public static bool operator !=(CardData left, CardData right) => !left.Equals(right);

    public void resetStats()
    {
        this.health = this.original_health;
        this.attack = this.original_attack;
    }

    public override string ToString()
    {
        string result = $"{cardName}";
        switch (cardType)
        {
            case CardBase.CardType.Monster:
                result += $"|{attack}/{health}";
                if (monsterTagCount > 0)
                {
                    var tags = new List<string>();
                    if (monsterTagCount > 0) tags.Add(monsterTag0.ToString().Substring(0, Math.Min(3, monsterTag0.ToString().Length)));
                    if (monsterTagCount > 1) tags.Add(monsterTag1.ToString().Substring(0, Math.Min(3, monsterTag1.ToString().Length)));
                    if (monsterTagCount > 2) tags.Add(monsterTag2.ToString().Substring(0, Math.Min(3, monsterTag2.ToString().Length)));
                    if (monsterTagCount > 3) tags.Add(monsterTag3.ToString().Substring(0, Math.Min(3, monsterTag3.ToString().Length)));
                    if (monsterTagCount > 4) tags.Add(monsterTag4.ToString().Substring(0, Math.Min(3, monsterTag4.ToString().Length)));
                    result += $" | {string.Join(", ", tags)}";
                }
                break;

            case CardBase.CardType.Spell:
                if (spellEffectCount > 0)
                {
                    var effects = new List<string>();
                    if (spellEffectCount > 0) effects.Add(spellEffect0.ToString().Substring(0, Math.Min(3, spellEffect0.ToString().Length)));
                    if (spellEffectCount > 1) effects.Add(spellEffect1.ToString().Substring(0, Math.Min(3, spellEffect1.ToString().Length)));
                    if (spellEffectCount > 2) effects.Add(spellEffect2.ToString().Substring(0, Math.Min(3, spellEffect2.ToString().Length)));
                    if (spellEffectCount > 3) effects.Add(spellEffect3.ToString().Substring(0, Math.Min(3, spellEffect3.ToString().Length)));
                    if (spellEffectCount > 4) effects.Add(spellEffect4.ToString().Substring(0, Math.Min(3, spellEffect4.ToString().Length)));
                    result += $" | {string.Join(", ", effects)}";
                }

                if (spellNumberCount > 0)
                {
                    var numbers = new List<int>();
                    if (spellNumberCount > 0) numbers.Add(spellNumber0);
                    if (spellNumberCount > 1) numbers.Add(spellNumber1);
                    if (spellNumberCount > 2) numbers.Add(spellNumber2);
                    if (spellNumberCount > 3) numbers.Add(spellNumber3);
                    if (spellNumberCount > 4) numbers.Add(spellNumber4);
                    result += $" | {string.Join(", ", numbers)}";
                }
                break;
        }

        return result;
    }
    public bool HasTag(MonsterCard.Tag tag)
    {
        if (monsterTagCount > 0 && monsterTag0 == tag) return true;
        if (monsterTagCount > 1 && monsterTag1 == tag) return true;
        if (monsterTagCount > 2 && monsterTag2 == tag) return true;
        if (monsterTagCount > 3 && monsterTag3 == tag) return true;
        if (monsterTagCount > 4 && monsterTag4 == tag) return true;
        return false;
    }

    public IEnumerable<MonsterCard.Tag> GetMonsterTags()
    {
        for (int i = 0; i < monsterTagCount; i++)
        {
            yield return i switch
            {
                0 => monsterTag0,
                1 => monsterTag1,
                2 => monsterTag2,
                3 => monsterTag3,
                4 => monsterTag4,
                _ => throw new ArgumentOutOfRangeException(nameof(i), "Invalid tag index")
            };
        }
    }

    public string GetShortFormCardDataString(CardData c)
    {
        if (c.cardType == CardBase.CardType.Spell)
        {
            int no_spells = Math.Min(c.spellEffectCount, 5);
            int no_spellNumbers = Math.Min(c.spellNumberCount, 5);
            string name = SafeShort(c.cardName.ToString(), 7);

            string labelText = $"{name}";

            for (int i = 0; i < no_spells; i++)
            {
                // Using switch because properties are fields, no reflection on struct fields
                SpellCard.SpellEffect effectVal = i switch
                {
                    0 => c.spellEffect0,
                    1 => c.spellEffect1,
                    2 => c.spellEffect2,
                    3 => c.spellEffect3,
                    4 => c.spellEffect4,
                    _ => SpellCard.SpellEffect.None
                };

                string effectStr = SafeShort(effectVal.ToString(), 7);

                int numberVal = i switch
                {
                    0 => c.spellNumber0,
                    1 => c.spellNumber1,
                    2 => c.spellNumber2,
                    3 => c.spellNumber3,
                    4 => c.spellNumber4,
                    _ => 0
                };

                labelText += $" E{i + 1}: {effectStr}|{numberVal}";
                if (i < no_spells - 1) labelText += ",";
            }

            return labelText;
        }
        else if (c.cardType == CardBase.CardType.Monster)
        {
            string name = SafeShort(c.cardName.ToString(), 7);
            string labelText = $"{name}, atk({c.attack}), health({c.health})";

            int maxTags = Math.Min(c.monsterTagCount, 5);
            List<string> tags = new();

            for (int i = 0; i < maxTags; i++)
            {
                MonsterCard.Tag tagVal = i switch
                {
                    0 => c.monsterTag0,
                    1 => c.monsterTag1,
                    2 => c.monsterTag2,
                    3 => c.monsterTag3,
                    4 => c.monsterTag4,
                    _ => throw new ArgumentOutOfRangeException(nameof(i), $"Invalid index: {i}")
                };

                string tagStr = tagVal.ToString();
                if (tagStr.Length > 4) tagStr = tagStr.Substring(0, 4);

                if (!string.IsNullOrEmpty(tagStr))
                    tags.Add(tagStr);
            }

            if (tags.Count > 0)
                labelText += ", tags: " + string.Join(", ", tags);

            return labelText;
        }

        return "Empty";
    }

    private string SafeShort(string str, int maxLength = 7)
    {
        if (string.IsNullOrEmpty(str))
            return "";
        return str.Length <= maxLength ? str : str.Substring(0, maxLength);
    }

    public void updateImageID(int new_imgID)
    {
        imgID = new_imgID;
    }

    
}
