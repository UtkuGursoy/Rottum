using System.Linq;

public class HarbingerEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        int HARBINGER_DAMAGE = GameBalance.HarbingerDamage;

        ulong opponentId = snapshot.playerSnapshots.Keys.First(id => id != location.PlayerId);

        SnapshotUtils.Deal_DirectDamageToPlayer(
                damageAmount: HARBINGER_DAMAGE,
                sourceCard: location.TagCard,
                targetPlayerId: opponentId,
                actionType: ActionType.HarbingerDamagesOpponent,
                messageTemplate: "Harbinger dealt {damage} damage to player {targetPlayer}",
                snapshot: snapshot);
    }
}
