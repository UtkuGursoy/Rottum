using System;

public class Deal_Damage_Directly : ISpellTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.Spell;

    private readonly string targetPlayerType; // "player" or "opponent"

    public Deal_Damage_Directly(string targetPlayerType = "opponent")
    {
        if (targetPlayerType != "player" && targetPlayerType != "opponent")
            throw new ArgumentException("targetPlayerType must be 'player' or 'opponent'");

        this.targetPlayerType = targetPlayerType;
    }

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot, int tagIndex)
    {
        var sourceCard = location.TagCard;
        int damage = SnapshotUtils.GetSpellNumberFromIndex(location.TagCard,tagIndex);

        ulong targetPlayerId = targetPlayerType == "player"
            ? location.PlayerId
            : SnapshotUtils.GetOpponentId(location.PlayerId, snapshot);

        SnapshotUtils.Deal_DirectDamageToPlayer(
            damageAmount: damage,
            sourceCard: sourceCard,
            targetPlayerId: targetPlayerId,
            actionType: ActionType.SpellDamagesPlayer, // adjust if needed
            messageTemplate: $"Spell dealt {damage} damage to player {targetPlayerType}",
            snapshot: snapshot);
    }
}
