using System.Collections.Generic;

public class RockAndRollDeckBuilder : IDeckBuilder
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
            ("Bassist", 3),
            ("Technician", 2));

        AddCards(CardCategory.Trump,
            ("Lead Singer", 1));

        cards.AddRange(CardConverter.LoadClassRandomPool(cardClass, 2, CardCategory.Neutral));
        cards.AddRange(CardConverter.LoadClassRandomPool(cardClass, 2, CardCategory.Neutral));

        AddCardsWithEditability(CardCategory.Basic, CardEditability.ByBatchPhase,
            ("Guitar", 2),
            ("Applause", 2));

        AddCardsWithEditability(CardCategory.BasicBoss, CardEditability.ByBatchPhase,
            ("Piano", 1));

        AddCardsWithEditability(CardCategory.Basic, CardEditability.ByCombPhase,
            ("Guitar", 2),
            ("Applause", 2));

        AddCardsWithEditability(CardCategory.BasicBoss, CardEditability.ByCombPhase,
            ("Piano", 1));

        return cards;
    }
}
