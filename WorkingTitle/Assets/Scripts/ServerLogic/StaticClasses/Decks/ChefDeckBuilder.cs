using System.Collections.Generic;

public class ChefDeckBuilder : IDeckBuilder
{
    public List<CardData> BuildDeck(CardBase.CardClass cardClass)
    {
        var cards = new List<CardData>();

        void AddCardsWithEditability(CardCategory category, CardEditability editability, params (string name, int count)[] entries)
        {
            foreach (var (name, count) in entries)
                cards.AddRange(CardConverter.LoadCardCopies(cardClass, "Base", name, count, category, editability));
        }

        void AddCards(CardCategory category, params (string name, int count)[] entries)
            => AddCardsWithEditability(category, CardEditability.None, entries);

        AddCards(CardCategory.Main,
            ("Fish and Chips", 3),
            ("Spices", 2));

        AddCards(CardCategory.Trump,
            ("Hot Wings", 1));

        cards.AddRange(CardConverter.LoadClassRandomPool(cardClass, 2, CardCategory.Neutral));
        cards.AddRange(CardConverter.LoadClassRandomPool(cardClass, 2, CardCategory.Neutral));

        AddCardsWithEditability(CardCategory.Basic, CardEditability.ByBatchPhase,
            ("Rice", 2),
            ("Cook", 2));

        AddCardsWithEditability(CardCategory.BasicBoss, CardEditability.ByBatchPhase,
            ("Spaghetti", 1));

        AddCardsWithEditability(CardCategory.Basic, CardEditability.ByCombPhase,
            ("Rice", 2),
            ("Cook", 2));

        AddCardsWithEditability(CardCategory.BasicBoss, CardEditability.ByCombPhase,
            ("Spaghetti", 1));

        return cards;
    }
}
