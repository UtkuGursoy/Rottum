using System;
using UnityEngine;
using Unity.Collections;
using Unity.Netcode;
using System.Collections.Generic;

public class EvasiveEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.OnDamageCalculationDefender;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        var card = location.TagCard;
        if (SnapshotUtils.rng.NextDouble() < 0.25)
        {
            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.DamageEvaded,
                sourceCardID = card.cardData.instanceID,
                message = $"{card.cardData.cardName} evaded the damage!"
            });

            location.AttackCancelled = true;
        }
    }

}