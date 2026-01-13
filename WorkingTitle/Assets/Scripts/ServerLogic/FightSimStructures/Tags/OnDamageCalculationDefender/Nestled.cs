using System;

public class NestledEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.OnDamageCalculationDefender;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        var target = location.TagCard;
        int lane = location.LaneIndex;
        int zone = location.ZoneIndex;

        var playerSnapshot = snapshot.playerSnapshots[location.PlayerId];
        var board = playerSnapshot.board;

        int neighbors = 0;

        // Convert (lane, zone) to linear index
        int index = lane * 2 + zone;

        // Check adjacent indices
        int[] neighborIndices = { index - 1, index + 1 };

        foreach (int neighborIndex in neighborIndices)
        {
            if (neighborIndex < 0 || neighborIndex >= board.LaneCount() * 2)
                continue;

            int neighborLane = neighborIndex / 2;
            int neighborZone = neighborIndex % 2;

            var neighborCard = board.GetLane(neighborLane).GetZone(neighborZone);
            if (SnapshotUtils.IsValidMonster(neighborCard))
                neighbors++;
        }

        if (neighbors > 0)
        {
            int damageReduction = neighbors * 4;
            location.damageTaken = Math.Max(0, location.damageTaken - damageReduction);

            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.DamageReduced,
                sourcePlayerID = location.PlayerId,
                sourceCardID = target.cardData.instanceID,
                value = damageReduction,
                message = $"{target.cardData.cardName} Nestled: reduced damage by {damageReduction} ({neighbors} neighbors)"
            });
        }
    }
}