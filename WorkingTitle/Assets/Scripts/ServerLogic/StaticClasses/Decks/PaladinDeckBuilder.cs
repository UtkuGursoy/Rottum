using System.Collections.Generic;

public class PaladinDeckBuilder : IDeckBuilder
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
            ("Lightwarden", 3),
            ("Shieldwarden", 2));

        AddCards(CardCategory.Trump,
            ("Shieldlord", 1));

        cards.AddRange(CardConverter.LoadClassRandomPool(cardClass, 2, CardCategory.Neutral));
        cards.AddRange(CardConverter.LoadClassRandomPool(cardClass, 2, CardCategory.Neutral));

        AddCardsWithEditability(CardCategory.Basic, CardEditability.ByBatchPhase,
            ("Young Man", 2),
            ("Attack", 2));

        AddCardsWithEditability(CardCategory.BasicBoss, CardEditability.ByBatchPhase,
            ("Old Man", 1));

        AddCardsWithEditability(CardCategory.Basic, CardEditability.ByCombPhase,
            ("Young Man", 2),
            ("Attack", 2));

        AddCardsWithEditability(CardCategory.BasicBoss, CardEditability.ByCombPhase,
            ("Old Man", 1));

        return cards;
    }
}
