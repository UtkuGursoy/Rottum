using System;

public class RallyEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        var playerSnap = snapshot.playerSnapshots[location.PlayerId];

        for (int laneIndex = 0; laneIndex < playerSnap.board.LaneCount(); laneIndex++)
        {
            var lane = playerSnap.board.GetLane(laneIndex);

            for (int zoneIndex = 0; zoneIndex < lane.ZoneCount(); zoneIndex++)
            {
                var currentCard = lane.GetZone(zoneIndex);
                if (currentCard == null)
                {
                    // Create a new 1/1 Pigeon card instance
                    var pigeon = SnapshotUtils.CreateToken(GameBalance.RallyTokenName,GameBalance.RallyTokenAttack,GameBalance.RallyTokenHealth);

                    // Assign it to the board
                    lane.SetZone(zoneIndex, pigeon);

                    GameBoard.Instance.actionLog.Add(new ActionLogEntry
                    {
                        actionType = ActionType.TokenSummoned,
                        sourcePlayerID = location.PlayerId,
                        sourceCardID = pigeon.cardData.instanceID,
                        sourceZoneIndex = zoneIndex,
                        sourceLaneIndex = laneIndex,
                        sourceATKAfter = GameBalance.RallyTokenAttack,
                        sourceHPAfter = GameBalance.RallyTokenHealth,
                        message = $"A 1/1 Pigeon was summoned by {location.TagCard.cardData.cardName} Lane:{laneIndex}, Zone: {zoneIndex} by {location.TagCard.cardData.cardName}."
                    });
                }
            }
        }
    }
}
