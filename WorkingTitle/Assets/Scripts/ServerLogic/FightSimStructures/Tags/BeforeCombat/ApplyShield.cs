public class ApplyShield : IMonsterTagEffect
{
    private readonly int shieldIncrement;

    public ApplyShield(int shieldIncrement)
    {
        this.shieldIncrement = shieldIncrement;
    }

    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        var card = location.TagCard;
        int beforeShield = card.shieldLeft;
        card.shieldLeft += shieldIncrement;

        GameBoard.Instance.actionLog.Add(new ActionLogEntry
        {
            actionType = ActionType.ShieldApplied,
            sourcePlayerID = location.PlayerId,
            sourceCardID = card.cardData.instanceID,
            value = shieldIncrement,
            message = $"Shield buff applied: shieldLeft increased from {beforeShield} to {card.shieldLeft}"
        });
    }
}