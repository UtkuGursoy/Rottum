using System.Collections.Generic;

public class SeasonEffect : IMonsterTagEffect
{
    private readonly string targetPosition;

    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        var playerSnap = snapshot.playerSnapshots[location.PlayerId];
        var board = playerSnap.board;

        // Iterate over all lanes on player's board
        for (int laneIndex = 0; laneIndex < board.LaneCount(); laneIndex++)
        {
            var lane = board.GetLane(laneIndex);

            // Iterate over all zones in the lane
            for (int zoneIndex = 0; zoneIndex < lane.ZoneCount(); zoneIndex++)
            {
                var cardInstance = lane.GetZone(zoneIndex);
                if (cardInstance != null && cardInstance.cardData.cardType == CardBase.CardType.Spell)
                {
                    // Increment spellImprovement by 10
                    cardInstance.spellImprovement += GameBalance.SeasonSpellImprovementIncrease;

                    GameBoard.Instance.actionLog.Add(new ActionLogEntry
                    {
                        actionType = ActionType.SpellsBuffed,
                        sourcePlayerID = location.PlayerId,
                        sourceCardID = cardInstance.cardData.instanceID,
                        value = 10,
                        message = $"SpellImprovement increased by 10 for spell in lane {laneIndex}, zone {zoneIndex}"
                    });
                }
            }
        }
    }
}