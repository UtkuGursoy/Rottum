using System;

public class ModifyDrawsSpell : ISpellTagEffect
{
    private readonly string targetPlayerType; // "player" or "opponent"
    private readonly string effectType;       // "increase" or "decrease"

    public ModifyDrawsSpell(string targetPlayerType = "player",string effectType = "increase")
    {
        if (targetPlayerType != "player" && targetPlayerType != "opponent")
            throw new ArgumentException("targetPlayerType must be 'player' or 'opponent'");
        if (effectType != "increase" && effectType != "decrease")
            throw new ArgumentException("effectType must be 'increase' or 'decrease'");

        this.targetPlayerType = targetPlayerType;
        this.effectType = effectType;
    }

    public TagActivationTiming ActivationTiming => TagActivationTiming.Spell;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot, int tagIndex)
    {
        int draws = SnapshotUtils.GetSpellNumberFromIndex(location.TagCard, tagIndex, true);
        if(draws>2){ draws = 2; }
        ulong targetPlayerId = targetPlayerType == "player"
            ? location.PlayerId
            : SnapshotUtils.GetOpponentId(location.PlayerId, snapshot);

        var targetPlayerSnap = snapshot.playerSnapshots[targetPlayerId];

        if (effectType == "increase")
        {
            targetPlayerSnap.cardsDrawnNext += draws;
        }
        else // decrease
        {
            targetPlayerSnap.cardsDrawnNext -= draws;
        }

        GameBoard.Instance.actionLog.Add(new ActionLogEntry
        {
            actionType = ActionType.DrawsModified,
            sourcePlayerID = location.PlayerId,
            sourceCardID = location.TagCard.cardData.instanceID,
            value = draws,
            message = $"Player {targetPlayerId} {(effectType == "increase" ? "draws more" : "draws less")} by {draws} next turn"
        });
    }
}
