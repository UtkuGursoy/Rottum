using System.Collections.Generic;

public interface ISpellTagEffect
{
    TagActivationTiming ActivationTiming { get; }
    public void ApplyEffect(CardLocation location, GameSnapshot snapshot, int tagIndex);
}
public static class SpellEffectRegistry
{
    private static readonly Dictionary<SpellCard.SpellEffect, ISpellTagEffect> effects = new()
    {

        // Deal Damage to Player
        { SpellCard.SpellEffect.Deal_Damage_To_Self, new Deal_Damage_Directly("player") },
        { SpellCard.SpellEffect.Deal_Damage_To_Opponent, new Deal_Damage_Directly("opponent") },

        // Modify Draws
        { SpellCard.SpellEffect.Increase_Draws_Player, new ModifyDrawsSpell("player") },
        { SpellCard.SpellEffect.Decrease_Draws_Player, new ModifyDrawsSpell("player","decrease") },
        { SpellCard.SpellEffect.Increase_Draws_Opponent, new ModifyDrawsSpell("opponent") },
        { SpellCard.SpellEffect.Decrease_Draws_Opponent, new ModifyDrawsSpell("opponent","decrease")},

        // Modify Attacks
        { SpellCard.SpellEffect.Less_Attacks_Lane_Opponent, new ModifyAttacksSpell("opponent", "lane","decrease") },
        { SpellCard.SpellEffect.Less_Attacks_ALL, new ModifyAttacksSpell("both", "all","decrease") },
        { SpellCard.SpellEffect.Less_Attacks_Opponent, new ModifyAttacksSpell("opponent", "all","decrease") },
        { SpellCard.SpellEffect.More_Attacks_Opponent, new ModifyAttacksSpell("opponent", "all") },
        { SpellCard.SpellEffect.More_Attacks_Player, new ModifyAttacksSpell("player", "all") },


        // Targeted Damage
        { SpellCard.SpellEffect.Deal_Damage, new Deal_Damage() },
        { SpellCard.SpellEffect.Deal_Damage_To_Monster, new Deal_Damage_To_Monster() },
        { SpellCard.SpellEffect.Deal_Damage_To_Lowest_Opponent_Health_Monster, new Deal_Targeted_Damage("lowest", "health") },
        { SpellCard.SpellEffect.Deal_Damage_To_Highest_Opponent_Health_Monster, new Deal_Targeted_Damage("highest", "health") },
        { SpellCard.SpellEffect.Deal_Damage_To_Highest_Opponent_Attack_Monster, new Deal_Targeted_Damage("highest", "attack") },
        { SpellCard.SpellEffect.Deal_Damage_To_Lowest_Opponent_Attack_Monster, new Deal_Targeted_Damage("lowest", "attack") },



        // Mass Stat Modification (True is reducing, False is increasing)
        { SpellCard.SpellEffect.Deal_Damage_To_All_Opponent_Monsters, new ModifyStatsEffect("health","opponent","all",true) },
        { SpellCard.SpellEffect.Deal_Damage_To_All_Monsters, new ModifyStatsEffect("health","both","all",true) },
        { SpellCard.SpellEffect.Deal_Damage_To_Lane, new ModifyStatsEffect("health","both","lane",true) },
        { SpellCard.SpellEffect.Deal_Damage_To_Opponent_Lane, new ModifyStatsEffect("health","opponent","lane",true) },
        { SpellCard.SpellEffect.Increase_Health_All, new ModifyStatsEffect("health","both","all",false) },
        { SpellCard.SpellEffect.Increase_Health_Player, new ModifyStatsEffect("health","player","all",false) },
        { SpellCard.SpellEffect.Decrease_Attack_All, new ModifyStatsEffect("attack","both","all",true) },
        { SpellCard.SpellEffect.Decrease_Attack_Opponent, new ModifyStatsEffect("attack","opponent","all",true) },
        { SpellCard.SpellEffect.Decrease_Attack_Player, new ModifyStatsEffect("attack","player","all",true) },
        { SpellCard.SpellEffect.Increase_Attack_Player, new ModifyStatsEffect("attack","player","all",false) },
        { SpellCard.SpellEffect.Deal_Damage_To_Own_Monsters, new ModifyStatsEffect("health","player","all",true) },



        
    };

    public static bool TryGetEffect(SpellCard.SpellEffect effect, out ISpellTagEffect result)
        => effects.TryGetValue(effect, out result);


    public static void TryApplySpellEffect(
    ulong playerId,
    int laneIndex,
    int zoneIndex,
    BattleCardInstance card,
    GameSnapshot snapshot,
    TagActivationTiming timing)
    {
        if (card == null) return;

        if (card.cardData.cardType != CardBase.CardType.Spell) return;

        var cardData = card.cardData;

        // Check up to 5 spell effects on the card
        for (int i = 0; i < cardData.spellEffectCount; i++)
        {
            var effectEnum = GetSpellEffectAt(cardData, i);

            /// Extract the specific effect
            if (effectEnum == SpellCard.SpellEffect.None)
                continue;

            /// Check the effect is in the registry
            if (!TryGetEffect(effectEnum, out var effect))
                continue;

            /// Check the timing is correct
            if (effect.ActivationTiming != timing)
                continue;

            var location = new CardLocation()
            {
                PlayerId = playerId,
                LaneIndex = laneIndex,
                ZoneIndex = zoneIndex,
                TagCard = card
            };

            effect.ApplyEffect(location, snapshot, i);
        }

        // After applying all spell effects, send card to graveyard
        SnapshotUtils.sendToGrave(card, snapshot);

        GameBoard.Instance.actionLog.Add(new ActionLogEntry
        {
            actionType = ActionType.SpellToGrave,
            sourceCardID = cardData.instanceID,
            message = $"{cardData.cardName} sent to grave after usage"
        });
    }

    private static SpellCard.SpellEffect GetSpellEffectAt(CardData cardData, int index)
    {
        return index switch
        {
            0 => cardData.spellEffect0,
            1 => cardData.spellEffect1,
            2 => cardData.spellEffect2,
            3 => cardData.spellEffect3,
            4 => cardData.spellEffect4,
            _ => SpellCard.SpellEffect.None,
        };
    }



}
