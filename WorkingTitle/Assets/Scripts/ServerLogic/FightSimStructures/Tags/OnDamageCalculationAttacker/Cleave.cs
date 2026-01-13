using System.Diagnostics;
using System.Linq;
using UnityEngine;

public class CleaveEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.OnDamageCalculationAttacker;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        var otherCard = location.OtherCard;
        var cleaver = location.TagCard;

        // Cleave only triggers on monster attacking monster
        if (location.actionType != ActionType.MonsterAttackedMonsterResult)
            return;


        /// Give the opponentID, and location
        if (!SnapshotUtils.FindCardLocation(otherCard.cardData.instanceID, snapshot, out ulong opponentID, out int oppLaneIndex, out int oppZoneIndex))
            return;


        int cleaveZone = oppZoneIndex == 0 ? 1 : 0;

        var opponentSnapshot = snapshot.playerSnapshots[opponentID];
        var lane = opponentSnapshot.board.GetLane(oppLaneIndex);
        var cleaveTarget = lane.GetZone(cleaveZone);

        int cleaveDamage = cleaver.cardData.attack;

        if (cleaveTarget != null && cleaveTarget.cardData.cardType == CardBase.CardType.Monster)
        {
            SnapshotUtils.Deal_Damage_To_Monster(
                victim: cleaveTarget,
                damage_source: cleaver,
                damageAmount: cleaveDamage,
                damage_sourcePlayerId: location.PlayerId,
                victimPlayerId: opponentID,
                actionType: ActionType.CleaveDamage,
                messageTemplate: $"{cleaver.cardData.cardName} cleaved for {{damage}} damage to {{targetMonster}}!",
                snapshot: snapshot
            );
        }
    }
}
