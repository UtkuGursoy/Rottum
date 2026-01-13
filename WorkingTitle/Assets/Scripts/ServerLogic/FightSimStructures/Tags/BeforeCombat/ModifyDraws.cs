public class ModifyDraws : IMonsterTagEffect
{
    private readonly int drawIncrement;

    public ModifyDraws(int drawIncrement)
    {
        this.drawIncrement = drawIncrement;
    }

    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        var playerSnap = snapshot.playerSnapshots[location.PlayerId];

        playerSnap.cardsDrawnNext += drawIncrement;

        GameBoard.Instance.actionLog.Add(new ActionLogEntry
        {
            actionType = ActionType.DrawsModified,
            sourcePlayerID = location.PlayerId,
            sourceCardID = location.TagCard.cardData.instanceID,
            value = drawIncrement,
            message = $"Player {location.PlayerId} draws {drawIncrement} more/less next turn"
        });
    }
}
