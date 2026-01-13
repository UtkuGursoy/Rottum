using System.Collections.Generic;

public class WizardDeckBuilder : IDeckBuilder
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
            ("Frostblast", 3),
            ("Sharknado", 2));

        AddCards(CardCategory.Trump,
            ("Old Prophet", 1));

        cards.AddRange(CardConverter.LoadClassRandomPool(cardClass, 2, CardCategory.Neutral));
        cards.AddRange(CardConverter.LoadClassRandomPool(cardClass, 2, CardCategory.Neutral));

        AddCardsWithEditability(CardCategory.Basic, CardEditability.ByBatchPhase,
            ("Student", 2),
            ("Storm", 2));

        AddCardsWithEditability(CardCategory.BasicBoss, CardEditability.ByBatchPhase,
            ("Teacher", 1));

        AddCardsWithEditability(CardCategory.Basic, CardEditability.ByCombPhase,
            ("Student", 2),
            ("Storm", 2));

        AddCardsWithEditability(CardCategory.BasicBoss, CardEditability.ByCombPhase,
            ("Teacher", 1));

        return cards;
    }
}
