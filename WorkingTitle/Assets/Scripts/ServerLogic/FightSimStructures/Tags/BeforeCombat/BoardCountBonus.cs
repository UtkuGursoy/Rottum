using System.Collections.Generic;

public class BoardCountBonusEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    private readonly int requiredCardCount;

    public BoardCountBonusEffect(int requiredCardCount)
    {
        this.requiredCardCount = requiredCardCount;
    }

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        var playerSnap = snapshot.playerSnapshots[location.PlayerId];
        var board = playerSnap.board;

        int cardCount = 0;

        for (int laneIndex = 0; laneIndex < board.LaneCount(); laneIndex++)
        {
            var lane = board.GetLane(laneIndex);
            for (int zoneIndex = 0; zoneIndex < lane.ZoneCount(); zoneIndex++)
            {
                if (lane.GetZone(zoneIndex) != null)
                {
                    cardCount++;
                }
            }
        }

        if (cardCount == requiredCardCount && GameBalance.BoardCountBuffTable.TryGetValue(requiredCardCount, out var bonus))
        {
            var cardDataCopy = location.TagCard.cardData;
            int beforeATK = cardDataCopy.attack;
            int beforeHP = cardDataCopy.health;

            cardDataCopy.attack += bonus.attack;
            cardDataCopy.health += bonus.health;
            location.TagCard.cardData = cardDataCopy;

            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.BuffApplied,
                sourcePlayerID = location.PlayerId,
                sourceCardID = cardDataCopy.instanceID,
                sourceATKBefore = beforeATK,
                sourceATKAfter = cardDataCopy.attack,
                sourceHPBefore = beforeHP,
                sourceHPAfter = cardDataCopy.health,
                message = $"Exactly {requiredCardCount} cards → +{bonus.attack}/+{bonus.health} buff"
            });
        }
    }
}
