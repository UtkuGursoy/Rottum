using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

public interface IMonsterTagEffect
{
    TagActivationTiming ActivationTiming { get; }
    public void ApplyEffect(CardLocation location, GameSnapshot snapshot);
}

public static class MonsterTagEffectRegistry
{
    private static readonly Dictionary<MonsterCard.Tag, IMonsterTagEffect> effects = new()
    {
        /// Before Combat
        { MonsterCard.Tag.Stinky, new StinkyEffect() },
        { MonsterCard.Tag.Cooperative, new CooperativeEffect() },
        { MonsterCard.Tag.Shield, new CompositeEffect(new ApplyShield(1), new ShieldEffect()) },
        { MonsterCard.Tag.Shield2, new CompositeEffect(new ApplyShield(2), new ShieldEffect()) },
        { MonsterCard.Tag.ExtraSwing, new MoreAttacks(1) },
        { MonsterCard.Tag.Rampager, new MoreAttacks(2) },
        { MonsterCard.Tag.SingleStrike, new MoreAttacks(-1) },
        { MonsterCard.Tag.Insightful, new ModifyDraws(1) },
        { MonsterCard.Tag.Lockout, new ModifyDraws(-1) },
        { MonsterCard.Tag.Ambush, new AmbushEffect() },
        { MonsterCard.Tag.Sanctuary, new SanctuaryEffect() },
        { MonsterCard.Tag.Overstuffed, new OverstuffedEffect() },
        { MonsterCard.Tag.LeftHanded, new PositionEffect("Left") },
        { MonsterCard.Tag.Nucleus, new PositionEffect("Middle") },
        { MonsterCard.Tag.RightHanded, new PositionEffect("Right") },
        { MonsterCard.Tag.Season, new SeasonEffect() },
        { MonsterCard.Tag.SoloStrider, new BoardCountBonusEffect(1) },
        { MonsterCard.Tag.Calculated, new BoardCountBonusEffect(2) },
        { MonsterCard.Tag.Normal, new BoardCountBonusEffect(3) },
        { MonsterCard.Tag.Swarmer, new BoardCountBonusEffect(4) },
        { MonsterCard.Tag.FullHouse, new BoardCountBonusEffect(6) },
        { MonsterCard.Tag.Harbinger, new HarbingerEffect() },
        { MonsterCard.Tag.Hexlock, new HexlockEffect() },
        { MonsterCard.Tag.Challenger, new ChallengerEffect() },
        { MonsterCard.Tag.Rally, new RallyEffect() },
        { MonsterCard.Tag.OpenLeft, new PositionAbandonedEffect("Left") },
        { MonsterCard.Tag.Hollowpath, new PositionAbandonedEffect("Middle") },
        { MonsterCard.Tag.OpenRight, new PositionAbandonedEffect("Right") },
        { MonsterCard.Tag.Recycler, new SummonTypeFrom("top","grave","monster") },
        { MonsterCard.Tag.Spellslinger, new SummonTypeFrom("top","deck","spell") },
        { MonsterCard.Tag.Researcher, new SummonTypeFrom("bottom","deck","spell") },
        { MonsterCard.Tag.Nostalgia, new SummonTypeFrom("bottom","grave","monster") },
        { MonsterCard.Tag.Conscriptor, new SummonTypeFrom("top","deck","monster") },
        { MonsterCard.Tag.Assassin, new AssassinEffect() },
        
        /// DamageCalcDefender
        { MonsterCard.Tag.Nestled, new NestledEffect() },
        { MonsterCard.Tag.Evasive, new EvasiveEffect() },
        { MonsterCard.Tag.Slippery, new SlipperyEffect() },
        { MonsterCard.Tag.Spellproof, new SpellproofEffect() },
        { MonsterCard.Tag.Thorns, new ThornsEffect() },


        /// DamageCalcAttacker
        { MonsterCard.Tag.Overkill, new OverkillEffect() },
        { MonsterCard.Tag.Cleave, new CleaveEffect() },

        /// AfterRpimd
        { MonsterCard.Tag.Regrowth, new RegrowthEffect() },

        // OnDamageSurvived
        { MonsterCard.Tag.Enrage, new EnrageEffect() },

        // OnDeath
        { MonsterCard.Tag.Deathburst, new DeathburstEffect() },


        // Add all tags here...
    };

    public static bool TryGetEffect(MonsterCard.Tag tag, out IMonsterTagEffect effect)
        => effects.TryGetValue(tag, out effect);


    public static (bool damageCancelled, int damageAmount) ApplyTagEffectsInOrder(
    BattleCardInstance otherCard, ///Other card relevant to the tag (if relevant)
    BattleCardInstance tagCard, ///The card the tag is attached to
    int damageTaken,
    ulong playerId,
    GameSnapshot snapshot,
    TagActivationTiming timing,
    ActionType actionType)
    {
        /// Applies Tags for the tagCard In the specified Tag Activation Order
        var tags = tagCard.cardData.GetMonsterTags();

        int updatedDamageTaken = damageTaken;

        var applicableTags = tagCard.cardData.GetMonsterTags()
            .Where(tag => MonsterTagEffectRegistry.TryGetEffect(tag, out var effect) && (effect.ActivationTiming == timing || effect.ActivationTiming == TagActivationTiming.MultipleTimings))
            .ToList();



        // Get the order list for this timing, fallback to no sorting if missing
        if (TagEffectOrder.TagPriorityByTiming.TryGetValue(timing, out var orderedTags) && orderedTags.Count > 0)
        {
            applicableTags.Sort((a, b) =>
            {
                int indexA = orderedTags.IndexOf(a);
                int indexB = orderedTags.IndexOf(b);

                // Tags not in the list get lowest priority (e.g. after those that are in the list)
                if (indexA == -1) indexA = int.MaxValue;
                if (indexB == -1) indexB = int.MaxValue;

                return indexA.CompareTo(indexB);
            });
        }

        foreach (var tag in applicableTags)
        {
            int laneIndex = -1;
            int zoneIndex = -1;
            SnapshotUtils.FindCardLocation(tagCard.cardData.instanceID, snapshot, out _, out laneIndex, out zoneIndex);
            if (MonsterTagEffectRegistry.TryGetEffect(tag, out var effect))
            {
                var location = new CardLocation
                {
                    PlayerId = playerId,
                    TagCard = tagCard,
                    OtherCard = otherCard,
                    LaneIndex = laneIndex,
                    ZoneIndex = zoneIndex,
                    AttackCancelled = false,
                    damageTaken = updatedDamageTaken,
                    actionType = actionType,
                    timing = timing
                };
                effect.ApplyEffect(location, snapshot);
                /// Update based on results
                updatedDamageTaken = location.damageTaken;
                if (location.AttackCancelled)
                    return (true, 0);
            }
        }

        // Attack isn't cancelled, and damageTaken updated if it was changed
        return (false, updatedDamageTaken);
    }

}
