using System.Collections.Generic;

public struct SpellTagDescription
{
    public string UserFacingDescription;
    public string LongerLLMDescription;

    public SpellTagDescription(string shortDesc, string longDesc)
    {
        UserFacingDescription = shortDesc;
        LongerLLMDescription = longDesc;
    }
}

public static class SpellTagDescriptions
{
    public static readonly Dictionary<SpellCard.SpellEffect, SpellTagDescription> Descriptions = new Dictionary<SpellCard.SpellEffect, SpellTagDescription>
    {
        {SpellCard.SpellEffect.Deal_Damage, new SpellTagDescription(
            "Delivers damage to the first valid target in opponent's lane",
            "A forceful strike designed to weaken resistance by applying concentrated energy or impact on a singular point or entity.") },
        {SpellCard.SpellEffect.Deal_Damage_To_Monster, new SpellTagDescription(
            "Damages a single monster specifically",
            "A precise burst of harm aimed at one entity, crafted to reduce vitality or disrupt function through concentrated effort.") },
        {SpellCard.SpellEffect.Deal_Damage_To_Opponent, new SpellTagDescription(
            "Inflicts damage directly to the opponent",
            "A hostile influence projecting harm toward an adversary, intending to diminish their strength, endurance, or resources in direct conflict.") },
        {SpellCard.SpellEffect.Deal_Damage_To_Self, new SpellTagDescription(
            "Damages yourself",
            "An inwardly focused impact that sacrifices the self, often triggering strategic benefits or preparing for future gains.") },
        {SpellCard.SpellEffect.Increase_Draws_Player, new SpellTagDescription(
            "Increases the number of cards the player draws",
            "An enriching effect that expands access to fresh options, enhancing foresight and broadening strategic possibilities on the next turn.") },
        {SpellCard.SpellEffect.Increase_Draws_Opponent, new SpellTagDescription(
            "Increases the number of cards the opponent draws",
            "A surprising boost to an adversary’s resources, unintentionally or strategically providing more choices and potential power next round.") },
        {SpellCard.SpellEffect.Decrease_Draws_Player, new SpellTagDescription(
            "Reduces the number of cards the player draws",
            "A limiting influence that restricts available resources and narrows options, forcing careful consideration and conservative play.") },
        {SpellCard.SpellEffect.Decrease_Draws_Opponent, new SpellTagDescription(
            "Reduces the number of cards the opponent draws",
            "A disruptive effect that constrains enemy options and curtails potential strategies by limiting access to new resources.") },
        {SpellCard.SpellEffect.Deal_Damage_To_All_Opponent_Monsters, new SpellTagDescription(
            "Damages all opponent monsters at once",
            "A sweeping assault affecting every enemy entity simultaneously, spreading harm across the opposing front without discrimination.") },
        {SpellCard.SpellEffect.Deal_Damage_To_All_Monsters, new SpellTagDescription(
            "Damages all monsters in play",
            "An encompassing effect distributing damage evenly to all entities, friend and foe alike, across the entire battlefield.") },
        {SpellCard.SpellEffect.Deal_Damage_To_Lane, new SpellTagDescription(
            "Damages all entities in a lane",
            "A focused blast aimed at a specific zone, inflicting harm on all occupants within that designated space.") },
        {SpellCard.SpellEffect.Deal_Damage_To_Opponent_Lane, new SpellTagDescription(
            "Damages opponent’s lane specifically",
            "A targeted strike weakening an adversary’s presence along one front, disrupting defenses or offensive positions there.") },
        {SpellCard.SpellEffect.Increase_Health_All, new SpellTagDescription(
            "Increases health of all monsters on the field",
            "A restorative wave that bolsters vitality and endurance collectively across every entity present on the battlefield.") },
        {SpellCard.SpellEffect.Increase_Health_Player, new SpellTagDescription(
            "Increases the player’s health",
            "A renewing effect centered on oneself, enhancing resilience and life force to better withstand future challenges.") },
        {SpellCard.SpellEffect.Decrease_Attack_All, new SpellTagDescription(
            "Reduces attack of all monsters on the field",
            "A dampening force that lowers offensive power universally, weakening the ability to inflict damage on any side.") },
        {SpellCard.SpellEffect.Decrease_Attack_Opponent, new SpellTagDescription(
            "Reduces opponents’ monsters attack",
            "A weakening influence targeting enemy offense, limiting their capacity to launch effective attacks or defenses.") },
        {SpellCard.SpellEffect.Decrease_Attack_Player, new SpellTagDescription(
            "Reduces the player’s monsters attack power",
            "A self-imposed restriction on offensive strength, often taken to enable other advantages or tactical maneuvers.") },
        {SpellCard.SpellEffect.Increase_Attack_Player, new SpellTagDescription(
            "Increases the player’s monsters attack power",
            "An empowering surge enhancing one’s ability to deal damage, boosting forcefulness and effectiveness in combat.") },
        {SpellCard.SpellEffect.Deal_Damage_To_Own_Monsters, new SpellTagDescription(
            "Damages the player’s own monsters",
            "A risky effect that harms allied entities, often as a necessary cost to trigger beneficial outcomes or clear obstacles.") },
        {SpellCard.SpellEffect.Deal_Damage_To_Lowest_Opponent_Health_Monster, new SpellTagDescription(
            "Deals damage to the opponent’s weakest monster by health",
            "A selective, opportunistic force that preys on vulnerability, always striking the frailest target to ensure maximum efficiency or removal.") },
        {SpellCard.SpellEffect.Deal_Damage_To_Highest_Opponent_Health_Monster, new SpellTagDescription(
            "Deals damage to the opponent’s strongest monster by health",
            "A bold and focused pressure that targets endurance, concentrating force against the bulkiest threat to whittle down the biggest wall.") },
        {SpellCard.SpellEffect.Deal_Damage_To_Highest_Opponent_Attack_Monster, new SpellTagDescription(
            "Deals damage to the opponent’s most powerful attack monster",
            "A surgical strike against offensive might, weakening the most dangerous presence before it has a chance to deal catastrophic harm.") },
        {SpellCard.SpellEffect.Deal_Damage_To_Lowest_Opponent_Attack_Monster, new SpellTagDescription(
            "Deals damage to the opponent’s weakest attacker",
            "A calculated culling of small threats, pruning low-powered enemies to tighten the board and eliminate support before it can grow.") },
        {SpellCard.SpellEffect.Less_Attacks_Lane_Opponent, new SpellTagDescription(
            "Reduces the attacks of enemy monsters in one lane",
            "A lane-specific dampening effect that suppresses aggression, disrupting momentum and muting impact in a focused combat zone.") },
        {SpellCard.SpellEffect.Less_Attacks_ALL, new SpellTagDescription(
            "Reduces the attacks of all monsters in play",
            "A field-wide shift that saps aggression across the board, softening every blow and lowering the overall threat level.") },
        {SpellCard.SpellEffect.Less_Attacks_Opponent, new SpellTagDescription(
            "Reduces the attacks of all opponent monsters",
            "A suppressive measure that targets enemy force, weakening their bite to swing momentum or prepare for a safer defense.") },
        {SpellCard.SpellEffect.More_Attacks_Opponent, new SpellTagDescription(
            "Increases the attacks of all opponent monsters",
            "An unexpected empowerment of adversaries, used to manipulate tempo, risk, or strategy through dangerous, sharpened pressure.") },
        {SpellCard.SpellEffect.More_Attacks_Player, new SpellTagDescription(
            "Increases the attacks of all your monsters",
            "An energizing surge that fuels your offense, amplifying potential damage and opening powerful opportunities for an overwhelming assault.") },
    };

    public static SpellTagDescription GetDescription(SpellCard.SpellEffect tag)
    {
        return Descriptions.TryGetValue(tag, out var desc) ? desc : new SpellTagDescription("Unknown tag", "No description available.");
    }
}
