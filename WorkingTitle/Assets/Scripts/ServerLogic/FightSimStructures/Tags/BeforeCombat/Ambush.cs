using System.Collections.Generic;
using System.Linq;
public class AmbushEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        ulong opponentId = snapshot.playerSnapshots.Keys.First(id => id != location.PlayerId);
        var opponentSnap = snapshot.playerSnapshots[opponentId];
        var opponentLane = opponentSnap.board.GetLane(location.LaneIndex);
        var opposingCard = opponentLane.GetZone(location.ZoneIndex);

        if (SnapshotUtils.IsValidMonster(opposingCard))
        {
            opposingCard.resetStats();
            SnapshotUtils.sendToGrave(opposingCard, snapshot);

            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.AmbushDestroyedMonster,
                sourcePlayerID = location.PlayerId,
                sourceCardID = location.TagCard.cardData.instanceID,
                targetPlayerID = opponentId,
                targetCardID = opposingCard.cardData.instanceID,
                message = $"Ambush destroyed {opposingCard.cardData.cardName}"
            });
        }
    }
}