using System;
using UnityEngine;
using Unity.Collections;
using Unity.Netcode;
using System.Collections.Generic;
using System.Linq;

public class ThornsEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.OnDamageCalculationDefender;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        int THORNS_DAMAGE = 8;

        /// Only on MonsterAttack
        if (location.actionType != ActionType.MonsterAttackedMonsterResult) { return; }

        var defender = location.TagCard;
        var attacker = location.OtherCard;
        ulong opponentId = snapshot.playerSnapshots.Keys.First(id => id != location.PlayerId);

        {
            SnapshotUtils.Deal_Damage_To_Monster(
                victim: attacker,
                damage_source: defender,
                damageAmount: THORNS_DAMAGE,
                damage_sourcePlayerId: location.PlayerId,
                victimPlayerId: opponentId,
                actionType: ActionType.ThornsDamage,
                messageTemplate: $"{location.TagCard} dealt {{damage}} thorns damage to {{targetMonster}}!",
                snapshot: snapshot
            );
        }

    }

}