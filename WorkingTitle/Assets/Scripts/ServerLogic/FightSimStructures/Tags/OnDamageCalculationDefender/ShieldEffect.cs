public class ShieldEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.OnDamageCalculationDefender;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        var target = location.TagCard;
        ulong playerId = location.PlayerId;

        if (target.shieldLeft > 0)
        {
            target.shieldLeft--;

            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.ShieldChargeUsed,
                sourcePlayerID = playerId,
                sourceCardID = target.cardData.instanceID,
                message = $"{target.cardData.cardName} Shield charge used"
            });

            if (target.shieldLeft == 0)
            {
                GameBoard.Instance.actionLog.Add(new ActionLogEntry
                {
                    actionType = ActionType.ShieldDepleted,
                    sourcePlayerID = playerId,
                    sourceCardID = target.cardData.instanceID,
                    message = $"{target.cardData.cardName} Shield depleted"
                });
            }

            // Cancel the attack damage since shield absorbed it
            location.AttackCancelled = true;
        }
    }
}
