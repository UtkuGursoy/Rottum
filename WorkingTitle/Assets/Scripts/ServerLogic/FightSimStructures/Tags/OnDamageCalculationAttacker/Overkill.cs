using System.Linq;
public class OverkillEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.OnDamageCalculationAttacker;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        var otherCard = location.OtherCard;
        var overkiller = location.TagCard;
        var otherCardHealth = otherCard.cardData.health;
        var actionType = location.actionType;

        // Only apply on Cleave or Monster Attacks
        if (actionType != ActionType.MonsterAttackedMonsterResult && actionType != ActionType.CleaveDamage) return;

        int targetHealthSimulated = otherCardHealth - location.damageTaken;

        if (targetHealthSimulated >= 0) return;

        int damageInflicted = 0 - targetHealthSimulated;


        ulong opponentId = snapshot.playerSnapshots.Keys.First(id => id != location.PlayerId);

        SnapshotUtils.Deal_DirectDamageToPlayer(
        damageInflicted,
        overkiller,
        opponentId,
        ActionType.OverkillDamage,
        "Overkill dealt {damage} damage to player {targetPlayer}",
        snapshot);
    }
}
