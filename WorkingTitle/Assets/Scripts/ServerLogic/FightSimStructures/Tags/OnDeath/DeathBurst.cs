using System.Diagnostics;
using System.Linq;
using UnityEngine;

public class DeathburstEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.OnDeath;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        int DEATHBURST_DAMAGE = GameBalance.DeathburstPlayerDamage;
        ulong opponentId = snapshot.playerSnapshots.Keys.First(id => id != location.PlayerId);


        SnapshotUtils.Deal_DirectDamageToPlayer(
            DEATHBURST_DAMAGE,
            location.TagCard,
            opponentId,
            ActionType.DeathburstDamage,
            "Deathburst dealt {damage} damage to player {targetPlayer}",
            snapshot);
    }
}
