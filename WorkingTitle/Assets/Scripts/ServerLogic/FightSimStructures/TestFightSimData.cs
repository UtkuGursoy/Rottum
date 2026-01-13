using Unity.Netcode;
using System.Linq;
using System;

public class GameBoardData
{
    public ulong Player0ClientId;
    public ulong Player1ClientId;

    public PlayerBoardState Player0Board;
    public PlayerBoardState Player1Board;

    public NetworkList<CardData> Player0Hand;
    public NetworkList<CardData> Player1Hand;

    public NetworkList<CardData> Player0Grave;
    public NetworkList<CardData> Player1Grave;

    public NetworkList<CardData> Player0Deck;
    public NetworkList<CardData> Player1Deck;
}

public class TestInstantiation
{
    private static CardData CreateMonsterCard(
    string name,
    int atk,
    int hp,
    string[] monsterTagNames = null,
    CardBase.CardClass cardClass = CardBase.CardClass.Neutral,
    string instanceID = null)
    {
        var card = new CardData
        {
            instanceID = string.IsNullOrEmpty(instanceID) ? name : instanceID,
            cardName = name,
            attack = atk,
            health = hp,
            cardClass = cardClass,
            cardType = CardBase.CardType.Monster,
            spellText = "",
            spellEffect0 = SpellCard.SpellEffect.None
        };

        if (monsterTagNames != null && monsterTagNames.Length > 0)
        {
            var parsedTags = monsterTagNames
                .Select(tagName => Enum.TryParse<MonsterCard.Tag>(tagName, ignoreCase: true, out var tag) ? tag : (MonsterCard.Tag?)null)
                .Where(tag => tag.HasValue)
                .Select(tag => tag.Value)
                .Take(5) // limit to 5 tags
                .ToArray();

            card.monsterTagCount = parsedTags.Length;
            if (parsedTags.Length > 0) card.monsterTag0 = parsedTags[0];
            if (parsedTags.Length > 1) card.monsterTag1 = parsedTags[1];
            if (parsedTags.Length > 2) card.monsterTag2 = parsedTags[2];
            if (parsedTags.Length > 3) card.monsterTag3 = parsedTags[3];
            if (parsedTags.Length > 4) card.monsterTag4 = parsedTags[4];
        }

        return card;
    }

    private static CardData CreateSpellCard(
        string name,
        SpellCard.SpellEffect spellEffect0,

        int[] spellNumbers,
        CardBase.CardClass cardClass = CardBase.CardClass.Neutral,
        string instanceID = null,
        string spellText = "",
        int spellEffectCount = 1)
    {
        var card = new CardData
        {
            instanceID = string.IsNullOrEmpty(instanceID) ? name : instanceID,
            cardName = name,
            attack = 0,  // Spells usually don't have attack
            health = 0,  // Spells usually don't have health
            cardClass = cardClass,
            cardType = CardBase.CardType.Spell,
            spellText = spellText,
            spellEffect0 = spellEffect0,
            spellEffectCount = spellEffectCount,
        };

        if (spellNumbers != null)
        {
            card.spellNumberCount = System.Math.Min(spellNumbers.Length, 5);
            if (card.spellNumberCount > 0) card.spellNumber0 = spellNumbers[0];
            if (card.spellNumberCount > 1) card.spellNumber1 = spellNumbers[1];
            if (card.spellNumberCount > 2) card.spellNumber2 = spellNumbers[2];
            if (card.spellNumberCount > 3) card.spellNumber3 = spellNumbers[3];
            if (card.spellNumberCount > 4) card.spellNumber4 = spellNumbers[4];
        }

        return card;
    }
    public static GameBoardData CreateTestGameBoardData()
    {

        // Local helper to create a zone with a card
        ZoneState CreateZone(CardData card)
        {
            return new ZoneState
            {
                hasCard = true,
                card = card
            };
        }

        // Create player boards
        var board0 = new PlayerBoardState
        {
            lane0 = new LaneState
            {
                zone1 = CreateZone(CreateMonsterCard("Player1, Lane 0 Zone 0", 1, 1, new[] { "Hexlock"})),
                zone2 = CreateZone(CreateSpellCard("Fireball", SpellCard.SpellEffect.Deal_Damage, new int[] { 10 }  )),
            },
            lane1 = new LaneState
            {
                zone1 = new ZoneState(),
                zone2 = new ZoneState(),
            },
            lane2 = new LaneState
            {
                zone1 = new ZoneState(),
                zone2 = new ZoneState(),
            }
        };

        var board1 = new PlayerBoardState
        {
            lane0 = new LaneState
            {
                zone1 = new ZoneState(),
                zone2 = new ZoneState(),
            },
            lane1 = new LaneState
            {
                zone1 = new ZoneState(),
                zone2 = new ZoneState(),
            },
            lane2 = new LaneState
            {
                zone1 = new ZoneState(),
                zone2 = new ZoneState(),
            }
        };



        // Create hands, graves, decks
        var hand0 = new NetworkList<CardData>();

        var grave0 = new NetworkList<CardData>();

        var deck0 = new NetworkList<CardData>();

        var hand1 = new NetworkList<CardData>();

        var grave1 = new NetworkList<CardData>();

        var deck1 = new NetworkList<CardData>();

        return new GameBoardData
        {
            Player0ClientId = 123,
            Player1ClientId = 456,
            Player0Board = board0,
            Player1Board = board1,
            Player0Hand = hand0,
            Player0Grave = grave0,
            Player0Deck = deck0,
            Player1Hand = hand1,
            Player1Grave = grave1,
            Player1Deck = deck1
        };
    }
}
