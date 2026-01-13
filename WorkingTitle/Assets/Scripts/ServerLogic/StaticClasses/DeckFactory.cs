using System.Collections.Generic;
using System;
using System.Diagnostics;
#if UNITY_EDITOR
using Mono.Cecil.Cil;
#endif
using UnityEngine;

public interface IDeckBuilder
{
    List<CardData> BuildDeck(CardBase.CardClass cardClass);
}

public enum CardCategory
{
    Neutral,
    Main,
    Trump,
    Basic,
    BasicBoss,

}
public enum CardEditability
{
    ByCombPhase,
    ByBatchPhase,
    None
}
public static class DeckFactory
{
    public static List<CardData> CreateDeckByClass(CardBase.CardClass cardClass)
    {
        IDeckBuilder builder = cardClass switch
        {
            CardBase.CardClass.Paladin => new PaladinDeckBuilder(),
            CardBase.CardClass.Trash => new TrashDeckBuilder(),
            CardBase.CardClass.Chef => new ChefDeckBuilder(),
            CardBase.CardClass.Rogue => new RogueDeckBuilder(),
            CardBase.CardClass.Wizard => new WizardDeckBuilder(),
            CardBase.CardClass.RockandRoll => new RockAndRollDeckBuilder(),
            CardBase.CardClass.Botanist => new BotanistDeckBuilder(),
            CardBase.CardClass.Zoologist => new ZoologistDeckBuilder(),
            CardBase.CardClass.TestClass => new TestClassDeckBuilder(),
            _ => throw new ArgumentOutOfRangeException(nameof(cardClass), $"No deck builder for class {cardClass}")
        };

        var deck = builder.BuildDeck(cardClass);
        
        ApplyUniqueIds(deck);
        deck.Shuffle();
        return deck;

    }

    private static void ApplyUniqueIds(List<CardData> cards)
    {
        for (int i = 0; i < cards.Count; i++)
        {
            var card = cards[i];
            card.instanceID = new Unity.Collections.FixedString64Bytes(Guid.NewGuid().ToString());
            cards[i] = card;
        }
    }
}
