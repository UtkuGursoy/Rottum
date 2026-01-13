using System;
using UnityEngine;
using Unity.Collections;
using Unity.Netcode;
using System.Collections.Generic;

public class SlipperyEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.OnDamageCalculationDefender;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        int ATTACK_REDUCTION = GameBalance.SlipperyAttackReduction;

        if (location.actionType != ActionType.MonsterAttackedMonsterResult){ return; }

        var defender = location.TagCard;
        var attacker = location.OtherCard;

        int atkBefore = attacker.cardData.attack;
        var cardData = attacker.cardData;
        cardData.attack -= ATTACK_REDUCTION;
        attacker.cardData = cardData;
        {
            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.AttackModified,
                sourcePlayerID = location.PlayerId,
                sourceCardID = defender.cardData.instanceID,
                targetCardID = attacker.cardData.instanceID,
                targetATKBefore = atkBefore,
                targetATKAfter = attacker.cardData.attack,
                value = ATTACK_REDUCTION,
                message = $"{defender.cardData.cardName} caused {attacker.cardData.cardName} to slip!!"
            });

        }
        location.damageTaken = Mathf.Max(0, location.damageTaken - 8);
    }

}