public class SpellproofEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.OnDamageCalculationDefender;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        var action = location.actionType;
        if (action == ActionType.SpellDamagedMonster)
        {
            int damageNegated = location.damageTaken;
            location.AttackCancelled = true;
            GameBoard.Instance.actionLog.Add(new ActionLogEntry
                {
                    actionType = ActionType.DamageReduced,
                    sourcePlayerID = location.PlayerId,
                    sourceCardID = location.TagCard.cardData.instanceID,
                    value = damageNegated,
                    message = $"{location.TagCard.cardData.cardName} Spellproof: reduced damage by {damageNegated} "
                });
        }

    }
}
