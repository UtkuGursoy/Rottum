using System;


public class Deal_Damage : ISpellTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.Spell;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot, int tagIndex)
    {
        ulong opponentId = SnapshotUtils.GetOpponentId(location.PlayerId, snapshot);

        var opponentSnap = snapshot.playerSnapshots[opponentId];
        var opponentLane = opponentSnap.board.GetLane(location.LaneIndex);

        var targetCard = opponentLane.GetZone(location.ZoneIndex);
        var sourceCard = location.TagCard;
        var sourceCardData = sourceCard.cardData;  // Make sure to get this before using!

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

        // Attacks opponent Directly
        if (targetCard == null)
        {
            SnapshotUtils.Deal_DirectDamageToPlayer(
                damageAmount: damage,
                sourceCard: sourceCard,
                targetPlayerId: opponentId,
                actionType: ActionType.SpellDamagesPlayer,
                messageTemplate: "Spell dealt {damage} damage to player {targetPlayer}",
                snapshot: snapshot);
        }

        else
        {

            // Deal Damage to Monster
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
}