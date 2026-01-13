using System.Collections.Generic;
using System.Linq;
public class AssassinEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        ulong opponentId = snapshot.playerSnapshots.Keys.First(id => id != location.PlayerId);
        var opponentSnap = snapshot.playerSnapshots[opponentId];

        BattleCardInstance lowestHealthMonster = null;
        int lowestHealth = int.MaxValue;

        // Loop over all lanes on opponent's board
        for (int laneIndex = 0; laneIndex < opponentSnap.board.LaneCount(); laneIndex++)
        {
            var lane = opponentSnap.board.GetLane(laneIndex);

            for (int zoneIndex = 0; zoneIndex < lane.ZoneCount(); zoneIndex++)
            {
                var card = lane.GetZone(zoneIndex);
                if (SnapshotUtils.IsValidMonster(card))
                {
                    if (card.cardData.health < lowestHealth)
                    {
                        lowestHealth = card.cardData.health;
                        lowestHealthMonster = card;
                    }
                }
            }
        }

        /// Kill lowest monster
        if (lowestHealthMonster != null)
        {
            lowestHealthMonster.resetStats();
            SnapshotUtils.sendToGrave(lowestHealthMonster, snapshot);

            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.AssassinDestroyedMonster,
                sourcePlayerID = location.PlayerId,
                sourceCardID = location.TagCard.cardData.instanceID,
                targetPlayerID = opponentId,
                targetCardID = lowestHealthMonster.cardData.instanceID,
                message = $"Ambush destroyed {lowestHealthMonster.cardData.cardName} with lowest health"
            });
        }
    }
    
}

