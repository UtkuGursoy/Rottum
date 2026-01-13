using System;
using System.Linq;

public class SummonTypeFrom : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    private readonly string fromPosition; // "top" or "bottom"
    private readonly string sourceLocation;     // "deck" or "grave"
    private readonly CardBase.CardType cardType;     // "monster" or "spell"

    public SummonTypeFrom(string fromPosition, string sourceLocation, string stringcardType)
    {
        this.fromPosition = fromPosition.ToLower();
        this.sourceLocation = sourceLocation.ToLower();
        if (stringcardType.ToLower() == "monster") { cardType = CardBase.CardType.Monster; }
        if (stringcardType.ToLower() == "spell") { cardType = CardBase.CardType.Spell; }
    }

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        var playerSnap = snapshot.playerSnapshots[location.PlayerId];
        var lane = playerSnap.board.GetLane(location.LaneIndex);

        int targetZone = 1 - location.ZoneIndex; // Opposite zone
        if (lane.GetZone(targetZone) != null) return; // Not empty

        var sourceList = sourceLocation switch
        {
            "deck" => playerSnap.deck,
            "grave" => playerSnap.grave,
            _ => throw new ArgumentException($"Invalid sourceLocation: {sourceLocation}")
        };

        if (sourceList == null || sourceList.Count == 0) return;

        BattleCardInstance sourceCard = null;

        if (fromPosition == "top")
        {
            foreach (var card in sourceList)
            {
                if (card.cardData.cardType == cardType)
                {
                    sourceCard = card;
                    break;
                }
            }
        }
        else if (fromPosition == "bottom")
        {
            for (int i = sourceList.Count - 1; i >= 0; i--)
            {
                if (sourceList[i].cardData.cardType == cardType)
                {
                    sourceCard = sourceList[i];
                    break;
                }
            }
        }

        if (sourceCard == null) return; //No Card found, maybe an animation later

        /// Remove from Base List
        sourceList.Remove(sourceCard);
        var instance = new BattleCardInstance(sourceCard.cardData);


        lane.SetZone(targetZone, instance);

        // Remove from source and instantiate
        sourceList.Remove(sourceCard);
        var new_card = new BattleCardInstance(sourceCard.cardData);

        lane.SetZone(targetZone, instance);

        GameBoard.Instance.actionLog.Add(new ActionLogEntry
        {
            actionType = ActionType.MonsterSummoned,
            sourceLocation = sourceLocation,
            sourceCardID = location.TagCard.cardData.instanceID,
            targetCardID = new_card.cardData.instanceID,
            sourcePlayerID = location.PlayerId,
            targetZoneIndex = targetZone,
            targetLaneIndex = location.LaneIndex,
            message = $"Summoned a {cardType} from {fromPosition} of {sourceLocation} into zone {targetZone}."
        });
    }
}
