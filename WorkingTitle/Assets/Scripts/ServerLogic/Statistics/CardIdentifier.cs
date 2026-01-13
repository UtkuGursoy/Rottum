
using System;
using System.Collections.Generic;
using Unity.Collections;


public struct CardIdentifier : IEquatable<CardIdentifier>
{
    public string cardName;
    public int originalAttack;
    public int originalHealth;
    public CardBase.CardClass cardClass;
    public CardBase.CardType cardType;
    public CardCategory internalCategory; 

    // Store up to two tags/effects as strings for CSV export
    public List<string> monsterTags;    // max 2 tags
    public List<string> spellEffects;   // max 2 effects

    public CardIdentifier(CardData data)
    {
        cardName = data.cardName.ToString();
        originalAttack = data.original_attack;
        originalHealth = data.original_health;
        cardClass = data.cardClass;
        cardType = data.cardType;
        internalCategory = data.internalCategory; 

        monsterTags = new List<string>();
        spellEffects = new List<string>();

        if (cardType == CardBase.CardType.Monster)
        {
            // Grab up to 2 monster tags as strings
            if (data.monsterTagCount > 0) monsterTags.Add(data.monsterTag0.ToString());
            if (data.monsterTagCount > 1) monsterTags.Add(data.monsterTag1.ToString());
        }
        else if (cardType == CardBase.CardType.Spell)
        {
            // Grab up to 2 spell effects as strings
            if (data.spellEffectCount > 0) spellEffects.Add(data.spellEffect0.ToString());
            if (data.spellEffectCount > 1) spellEffects.Add(data.spellEffect1.ToString());
        }
    }

    public override bool Equals(object obj)
    {
        return obj is CardIdentifier other && Equals(other);
    }

    public bool Equals(CardIdentifier other)
    {
        return cardName == other.cardName &&
               originalAttack == other.originalAttack &&
               originalHealth == other.originalHealth &&
               cardClass == other.cardClass &&
               cardType == other.cardType;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(cardName, originalAttack, originalHealth, cardClass, cardType);
    }

    public override string ToString()
    {
        return $"{cardName} ({cardClass}) {originalAttack}/{originalHealth} [{cardType}]";
    }
}



public class CardStats
{
    public int Wins { get; private set; }
    public int Losses { get; private set; }
    public int Ties { get; private set; }

    public void RecordWin() => Wins++;
    public void RecordLoss() => Losses++;
    public void RecordTie() => Ties++;

    public float WinRate => (Wins + Ties * 0.5f) / Math.Max(1, Wins + Losses + Ties);
}
