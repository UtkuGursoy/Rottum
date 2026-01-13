using System;
using UnityEngine.Rendering;

public class Deal_Damage_To_Monster : ISpellTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.Spell;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot, int tagIndex)
    {
        ulong opponentId = SnapshotUtils.GetOpponentId(location.PlayerId, snapshot);

        var opponentSnap = snapshot.playerSnapshots[opponentId];
        var opponentLane = opponentSnap.board.GetLane(location.LaneIndex);

        var targetCard = opponentLane.GetZone(location.ZoneIndex);
        var sourceCard = location.TagCard;

        int damage = SnapshotUtils.GetSpellNumberFromIndex(location.TagCard,tagIndex);

        // Set the targeted card if initial is invalid
        if (!SnapshotUtils.IsValidMonster(targetCard))
        {
            targetCard = null;
            for (int i = 0; i < opponentLane.ZoneCount(); i++)
            {
                if (i == location.ZoneIndex) continue;

                var zoneCard = opponentLane.GetZone(i);
                if (SnapshotUtils.IsValidMonster(zoneCard))
                {
                    targetCard = zoneCard;
                    break;
                }
            }
        }

        // Resolves without effect
        if (targetCard == null)
        {
            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.SpellFizzled,
                sourceCardID = sourceCard.cardData.instanceID,
                message = "No valid target, Resolved without effect"
            });
            return;
        }
        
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
