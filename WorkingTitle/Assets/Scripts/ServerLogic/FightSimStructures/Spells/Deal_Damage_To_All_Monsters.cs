using System;

public class Deal_Damage_To_All_Monsters : ISpellTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.Spell;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot, int tagIndex)
    {
        ulong opponentId = SnapshotUtils.GetOpponentId(location.PlayerId, snapshot);

        var opponentSnap = snapshot.playerSnapshots[opponentId];
        var sourceCard = location.TagCard;
        var sourceCardData = sourceCard.cardData;
        int damage = SnapshotUtils.GetSpellNumberFromIndex(location.TagCard,tagIndex);

        bool anyTargetHit = false;

        for (int laneIndex = 0; laneIndex < opponentSnap.board.LaneCount(); laneIndex++)
        {
            var lane = opponentSnap.board.GetLane(laneIndex);

            for (int zoneIndex = 0; zoneIndex < lane.ZoneCount(); zoneIndex++)
            {
                var targetCard = lane.GetZone(zoneIndex);

                if (!SnapshotUtils.IsValidMonster(targetCard)) continue;

                anyTargetHit = true;

                SnapshotUtils.Deal_Damage_To_Monster(
                    victim: targetCard,
                    damage_source: sourceCard,
                    damageAmount: damage,
                    damage_sourcePlayerId: location.PlayerId,
                    victimPlayerId: opponentId,
                    actionType: ActionType.SpellDamagedMonster,
                    messageTemplate: "Spell dealt {damage} damage to {targetMonster}",
                    snapshot: snapshot);
            }
        }

        if (!anyTargetHit)
        {
            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.SpellFizzled,
                sourceCardID = sourceCardData.instanceID,
                message = "No valid targets, resolved without effect"
            });
        }
    }
}