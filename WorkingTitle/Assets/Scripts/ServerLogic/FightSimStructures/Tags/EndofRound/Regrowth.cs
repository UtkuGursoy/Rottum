using System.Diagnostics;
using System.Linq;
using UnityEngine;

public class RegrowthEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.AfterCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        int REGROWTH_HEAL = GameBalance.RegrowthHealingAmount;

        {
            SnapshotUtils.Heal_Player(
                healedPlayerID: location.PlayerId,
                healingCard: location.TagCard,
                value: REGROWTH_HEAL,
                snapshot: snapshot
            );
        }
    }
}
