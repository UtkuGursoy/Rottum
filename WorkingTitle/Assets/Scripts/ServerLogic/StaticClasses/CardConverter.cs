using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Unity.Collections;

public static class CardConverter
{
    /// Loads a specified number of copies of a specific card.

    public static List<CardData> LoadCardCopies(CardBase.CardClass cardClass, string expansion, string cardName, int quantity, CardCategory category, CardEditability editability = CardEditability.None)
    {
        string folderPath = $"CardData/{cardClass}";
        var assets = Resources.LoadAll<CardBase>(folderPath);

        if (assets == null || assets.Length == 0)
            throw new Exception($"No cards found in path: Resources/{folderPath}");

        var matched = assets.FirstOrDefault(c => string.Equals(c.cardName, cardName, StringComparison.OrdinalIgnoreCase));

        if (matched == null)
            throw new Exception($"Card '{cardName}' not found in '{folderPath}'");

        var cardData = ConvertCardBaseToCardData(matched, category, editability);
        if (cardData == null)
            throw new Exception($"Failed to convert card: {cardName}");

        var list = new List<CardData>();
        for (int i = 0; i < quantity; i++)
        {
            list.Add(cardData);
        }

        return list;
    }

    /// <summary>
    /// Converts a CardBase ScriptableObject to a CardData struct.
    /// </summary>
    private static CardData ConvertCardBaseToCardData(CardBase card, CardCategory category, CardEditability editable)
    {
        var data = new CardData
        {
            instanceID = $"{card.instanceID}_{Guid.NewGuid()}",
            cardName = card.cardName,
            cardClass = card.cardClass,
            internalCategory = category,
            editability = editable,
            imgID = card.imgID,
        };
        /// if internalCategory == "Neutral" or ""
        if (card is MonsterCard monsterCard)
        {
            data.attack = monsterCard.attack;
            data.health = monsterCard.health;
            data.original_attack = monsterCard.attack;
            data.original_health = monsterCard.health;
            data.cardType = CardBase.CardType.Monster;

            // Add up to 5 tags
            data.monsterTagCount = Mathf.Min(monsterCard.tags.Count, 5);
            if (data.monsterTagCount > 0) data.monsterTag0 = monsterCard.tags[0];
            if (data.monsterTagCount > 1) data.monsterTag1 = monsterCard.tags[1];
            if (data.monsterTagCount > 2) data.monsterTag2 = monsterCard.tags[2];
            if (data.monsterTagCount > 3) data.monsterTag3 = monsterCard.tags[3];
            if (data.monsterTagCount > 4) data.monsterTag4 = monsterCard.tags[4];
        }
        else if (card is SpellCard spellCard)
        {
            data.cardType = CardBase.CardType.Spell;
            data.spellText = spellCard.spellText;

            // Add up to 5 spelleffects
            data.spellEffectCount = Mathf.Min(spellCard.spellEffectList.Count, 5);
            if (data.spellEffectCount > 0) data.spellEffect0 = spellCard.spellEffectList[0];
            if (data.spellEffectCount > 1) data.spellEffect1 = spellCard.spellEffectList[1];
            if (data.spellEffectCount > 2) data.spellEffect2 = spellCard.spellEffectList[2];
            if (data.spellEffectCount > 3) data.spellEffect3 = spellCard.spellEffectList[3];
            if (data.spellEffectCount > 4) data.spellEffect4 = spellCard.spellEffectList[4];



            // Add up to 5 numbers
            data.spellNumberCount = Mathf.Min(spellCard.spellNumbers.Count, 5);
            if (data.spellNumberCount > 0) data.spellNumber0 = spellCard.spellNumbers[0];
            if (data.spellNumberCount > 1) data.spellNumber1 = spellCard.spellNumbers[1];
            if (data.spellNumberCount > 2) data.spellNumber2 = spellCard.spellNumbers[2];
            if (data.spellNumberCount > 3) data.spellNumber3 = spellCard.spellNumbers[3];
            if (data.spellNumberCount > 4) data.spellNumber4 = spellCard.spellNumbers[4];
        }
        else
        {
            Debug.LogWarning($"Unknown card type: {card.name}");
            return default;
        }

        return data;
    }

    public static List<CardData> LoadClassRandomPool(CardBase.CardClass cardClass, int quantity, CardCategory category, CardEditability editability = CardEditability.None)
    {
        var allCards = Resources.LoadAll<CardBase>($"CardData/{cardClass}");
        var poolCards = allCards.Where(c => c.set == CardBase.CardSet.RandomPool).ToList();

        if (poolCards.Count == 0)
        {
            Debug.LogWarning($"No RandomPool cards found for class {cardClass}");
            return new List<CardData>();
        }

        var selected = poolCards[UnityEngine.Random.Range(0, poolCards.Count)];
        return LoadCardCopies(cardClass, "Base", selected.cardName, quantity, category, editability);
    }

    public static List<CardData> LoadRandomNeutralCard(int quantity, CardCategory category, CardEditability editability = CardEditability.None)
    {
        var allCards = Resources.LoadAll<CardBase>("CardData/Neutral").ToList();

        if (allCards.Count == 0)
        {
            Debug.LogWarning("No Neutral cards found.");
            return new List<CardData>();
        }

        var selected = allCards[UnityEngine.Random.Range(0, allCards.Count)];
        return LoadCardCopies(CardBase.CardClass.Neutral, "Base", selected.cardName, quantity, category, editability);
    }


}
