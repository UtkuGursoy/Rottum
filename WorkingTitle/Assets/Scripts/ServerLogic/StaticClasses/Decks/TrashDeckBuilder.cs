using System.Collections.Generic;

public class TrashDeckBuilder : IDeckBuilder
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
            ("Used Diaper", 3),
            ("Banana Peel", 2));

        AddCards(CardCategory.Trump,
            ("Garbage Truck", 1));

        cards.AddRange(CardConverter.LoadClassRandomPool(cardClass, 2, CardCategory.Neutral));
        cards.AddRange(CardConverter.LoadClassRandomPool(cardClass, 2, CardCategory.Neutral));

        AddCardsWithEditability(CardCategory.Basic, CardEditability.ByBatchPhase,
            ("Trash", 2),
            ("Stench", 2));

        AddCardsWithEditability(CardCategory.BasicBoss, CardEditability.ByBatchPhase,
            ("Landfill", 1));

        AddCardsWithEditability(CardCategory.Basic, CardEditability.ByCombPhase,
            ("Trash", 2),
            ("Stench", 2));

        AddCardsWithEditability(CardCategory.BasicBoss, CardEditability.ByCombPhase,
            ("Landfill", 1));

        return cards;
    }
}
