using System.Collections.Generic;

public struct MonsterTagDescription
{
    public string UserFacingDescription;
    public string LongerLLMDescription;

    public MonsterTagDescription(string shortDesc, string longDesc)
    {
        UserFacingDescription = shortDesc;
        LongerLLMDescription = longDesc;
    }
}

public static class MonsterTagDescriptions
{
    public static readonly Dictionary<MonsterCard.Tag, MonsterTagDescription> Descriptions = new Dictionary<MonsterCard.Tag, MonsterTagDescription>
    {
        {MonsterCard.Tag.Stinky, new MonsterTagDescription(
        $"Gains {GameBalance.StinkyBuffAttack}/{GameBalance.StinkyBuffHealth} if no friendly monster is in the same lane",
        "Carries a noticeable odor that tends to keep others away. Performs better on its own, growing more capable when not accompanied by friendly monsters.") },

        {MonsterCard.Tag.Assassin, new MonsterTagDescription(
        $"Destroys the lowest health monster your opponent has played",
        "A precise and deadly presence that eliminates the weakest enemy before the fight begins, striking swiftly from the shadows to gain an early edge.") },

        { MonsterCard.Tag.Cooperative, new MonsterTagDescription(
        $"Gains {GameBalance.CooperativeBuffAttack}/{GameBalance.CooperativeBuffHealth} if alongside a friendly monster",
        "Thrives in the company of allies, growing stronger and tougher when friendly monsters are nearby, relying on teamwork to boost its power and defense.") },

        {MonsterCard.Tag.Shield, new MonsterTagDescription(
        "Gains one shield, which blocks the first damage taken completely",
        "A sturdy, disciplined monster that protects itself with a shield. Built to block incoming attacks and defend its allies, it relies on its shield to absorb the first blow.") },

        {MonsterCard.Tag.Shield2, new MonsterTagDescription(
        "Gains two shields, which block the first two damage instances completely",
        "A heavily armored defender, equipped to absorb multiple attacks. It uses two shields to block the first two hits, standing firm against enemy strikes.") },

        {MonsterCard.Tag.ExtraSwing, new MonsterTagDescription(
        "Attacks an additional time",
        "A being or object defined by swift, repeated motions that extend its influence or impact multiple times during a single action or sequence.") },

        {MonsterCard.Tag.Rampager, new MonsterTagDescription(
        "Attacks two additional times",
        "A force marked by overwhelming, continuous bursts of energy, relentless in its pursuit, exerting power repeatedly with intense persistence.") },

        {MonsterCard.Tag.SingleStrike, new MonsterTagDescription(
        "Attacks only once",
        "An entity centered on precision and singular effort, focusing its energy into one deliberate, impactful motion rather than multiple attempts.") },

        {MonsterCard.Tag.Insightful, new MonsterTagDescription(
        "Draw one additional card next turn",
        "A thoughtful presence that perceives beyond immediate surroundings, gaining clarity or advantage by extending its awareness or understanding forward in time.") },

        {MonsterCard.Tag.Cleave, new MonsterTagDescription(
        "Also damages the other monster in the same lane",
        "A creature or item capable of affecting multiple targets simultaneously, exerting influence across boundaries or shared spaces in one forceful act.") },

        {MonsterCard.Tag.Overkill, new MonsterTagDescription(
        "Excess damage is dealt to the opponent",
        "An overwhelming force that surpasses immediate goals, capable of transferring excess effort beyond its initial target to further impacts.") },

        {MonsterCard.Tag.Ambush, new MonsterTagDescription(
        "Destroys opposing monster at round start",
        "A stealthy, opportunistic entity that preemptively neutralizes threats, taking advantage of timing and positioning to gain decisive advantage.") },

        {MonsterCard.Tag.Evasive, new MonsterTagDescription(
        "33% chance to dodge any form of damage",
        "A slippery, unpredictable presence that avoids harm by skillfully eluding attacks or hazards through agility or misdirection.") },

        {MonsterCard.Tag.Spellslinger, new MonsterTagDescription(
        "Plays the top spell of your deck in an empty zone next to this",
        "An agent adept at summoning or manifesting effects around it, projecting energies or actions into adjacent spaces with subtle control.") },

        {MonsterCard.Tag.Slippery, new MonsterTagDescription(
        $"Attacking monsters lose {GameBalance.SlipperyAttackReduction} ATK",
        "A deceptive entity that undermines its attackers by diminishing their strength or effectiveness through elusive or intangible qualities.") },

        {MonsterCard.Tag.Recycler, new MonsterTagDescription(
        "Plays the top monster in your graveyard in an empty zone next to this",
        "A being that draws upon remnants or past elements, breathing new life or function into discarded or lost components nearby.") },

        {MonsterCard.Tag.Enrage, new MonsterTagDescription(
        $"Gains +{GameBalance.EnrageAttackBuff} ATK after surviving damage",
        "A resilient force that grows stronger when challenged or damaged, fueled by conflict to increase its vigor and presence.") },

        {MonsterCard.Tag.Rally, new MonsterTagDescription(
        $"Fills all empty zones with {GameBalance.RallyTokenAttack}/{GameBalance.RallyTokenHealth} {GameBalance.RallyTokenName}s",
        "An inspiring presence that summons reinforcements or energy into nearby areas, uniting scattered elements into coordinated action.") },

        {MonsterCard.Tag.Overstuffed, new MonsterTagDescription(
        $"Gains {GameBalance.OverstuffedBuffAttack}/{GameBalance.OverstuffedBuffHealth} if the lane is full",
        "A densely packed entity thriving under fullness or completion, gaining strength and endurance when surrounded or supported to capacity.") },

        {MonsterCard.Tag.Season, new MonsterTagDescription(
        $"Your spells (excluding draw) gain +{GameBalance.SeasonSpellImprovementIncrease} this turn",
        "A temporal force that enhances other energies or actions within a limited window, imbuing surrounding elements with heightened potency.") },

        {MonsterCard.Tag.Deathburst, new MonsterTagDescription(
        $"On death, deals {GameBalance.DeathburstPlayerDamage} to the opponent",
        "A final, explosive release of energy or influence upon cessation, affecting the environment or opponents after its own end.") },

        {MonsterCard.Tag.Sanctuary, new MonsterTagDescription(
        $"If no opposing monsters were played here, gain {GameBalance.SanctuaryBuffAttack}/{GameBalance.SanctuaryBuffHealth}",
        "A calm, guarded presence that strengthens when uncontested, thriving in peaceful or undisturbed conditions.") },

        {MonsterCard.Tag.Regrowth, new MonsterTagDescription(
        $"Heals the player for {GameBalance.RegrowthHealingAmount} at the end of each turn",
        "A nurturing entity that restores vitality or health steadily over time, promoting recovery and resilience.") },

        {MonsterCard.Tag.LeftHanded, new MonsterTagDescription(
        $"Gains {GameBalance.PositionBuffAttack}/{GameBalance.PositionBuffHealth} when played in the left lane",
        "A creature or item benefiting from positioning at an edge or boundary, gaining advantage through lateral placement.") },

        {MonsterCard.Tag.RightHanded, new MonsterTagDescription(
        $"Gains {GameBalance.PositionBuffAttack}/{GameBalance.PositionBuffHealth} when played in the right lane",
        "A presence that thrives on the opposite edge, drawing strength from its position at the boundary or frontier.") },

        {MonsterCard.Tag.Nucleus, new MonsterTagDescription(
        $"Gains {GameBalance.PositionBuffAttack}/{GameBalance.PositionBuffHealth} when played in the middle lane",
        "A central figure or object that gains strength from occupying the middle or core position among surrounding elements.") },

        {MonsterCard.Tag.SoloStrider, new MonsterTagDescription(
        $"Gains {GameBalance.BoardCountBuffTable[1].attack}/{GameBalance.BoardCountBuffTable[1].health} if only 1 card is played",
        "An independent force that flourishes when isolated, drawing power from standing alone without companions.") },

        {MonsterCard.Tag.Calculated, new MonsterTagDescription(
        $"Gains {GameBalance.BoardCountBuffTable[2].attack}/{GameBalance.BoardCountBuffTable[2].health} if exactly 2 cards are played",
        "A strategic presence that gains advantage by pairing with exactly one other element, balancing interaction precisely.") },

        {MonsterCard.Tag.Normal, new MonsterTagDescription(
        $"Gains {GameBalance.BoardCountBuffTable[3].attack}/{GameBalance.BoardCountBuffTable[3].health} if exactly 3 cards are played",
        "A balanced force that gains from moderate company, thriving when surrounded by a typical or expected number of allies.") },

        {MonsterCard.Tag.Swarmer, new MonsterTagDescription(
        $"Gains {GameBalance.BoardCountBuffTable[4].attack}/{GameBalance.BoardCountBuffTable[4].health} if exactly 4 cards are played",
        "A collective entity benefiting from a full complement of companions, drawing strength from numbers and complete groups.") },

        {MonsterCard.Tag.Challenger, new MonsterTagDescription(
        $"If opposing a monster, gain {GameBalance.ChallengerBuffAttack}/{GameBalance.ChallengerBuffHealth}",
        "A confrontational entity that gains strength through direct opposition, thriving when facing adversaries head-on.") },

        {MonsterCard.Tag.Harbinger, new MonsterTagDescription(
        $"Deals {GameBalance.HarbingerDamage} to the opponent at round start",
        "A portentous figure that projects influence at the start of cycles, delivering consequences or warnings early.") },

        {MonsterCard.Tag.Hollowpath, new MonsterTagDescription(
        $"If middle lane is empty, gain {GameBalance.PositionAbandonedBuffAttack}/{GameBalance.PositionAbandonedBuffHealth}",
        "A presence empowered by emptiness or absence in a central area, drawing advantage from unoccupied space.") },

        {MonsterCard.Tag.OpenLeft, new MonsterTagDescription(
        $"If left lane is empty, gain {GameBalance.PositionAbandonedBuffAttack}/{GameBalance.PositionAbandonedBuffHealth}",
        "An entity gaining from an open or clear space to its left side, benefiting from lack of obstruction there.") },

        {MonsterCard.Tag.OpenRight, new MonsterTagDescription(
        $"If right lane is empty, gain {GameBalance.PositionAbandonedBuffAttack}/{GameBalance.PositionAbandonedBuffHealth}",
        "A figure strengthened by openness on its right, drawing advantage when no barriers or companions occupy that side.") },

        {MonsterCard.Tag.Researcher, new MonsterTagDescription(
        "Plays the bottom spell of your deck in the empty zone next to this card",
        "An inquisitive presence that summons knowledge or effects from the depths or bottom of its domain into immediate reach.") },

        {MonsterCard.Tag.Conscriptor, new MonsterTagDescription(
        "Plays the top monster of your deck in the empty zone next to this card",
        "A recruiter that calls forth allies or elements from the top of its available pool into action nearby.") },

        {MonsterCard.Tag.Nostalgia, new MonsterTagDescription(
        "Plays the bottom monster of your graveyard in the empty zone next to this card",
        "A being connected to the past, reanimating or reviving old elements or memories close to itself.") },

        {MonsterCard.Tag.Spellproof, new MonsterTagDescription(
        "Completely unaffected by spell damage",
        "A resilient figure unaffected by magical or energy-based assaults, standing firm against indirect or intangible threats.") },

        {MonsterCard.Tag.FullHouse, new MonsterTagDescription(
        $"Gains {GameBalance.BoardCountBuffTable[6].attack}/{GameBalance.BoardCountBuffTable[6].health} if exactly 4 cards are played",
        "A resilient figure unaffected by magical or energy-based assaults, standing firm against indirect or intangible threats.") },

        {MonsterCard.Tag.Hexlock, new MonsterTagDescription(
        "Disables all spells played in this lane",
        "A resilient figure unaffected by magical or energy-based assaults, standing firm against indirect or intangible threats.") },

        {MonsterCard.Tag.Lockout, new MonsterTagDescription(
        "Draw 1 Less card next turn",
        "A resilient figure unaffected by magical or energy-based assaults, standing firm against indirect or intangible threats.") },

        {MonsterCard.Tag.Nestled, new MonsterTagDescription(
        $"Blocks {GameBalance.NestledDamageReductionPerNeighbor} damage per neighbour when receiving damge",
        "A resilient figure unaffected by magical or energy-based assaults, standing firm against indirect or intangible threats.") },

        { MonsterCard.Tag.Thorns, new MonsterTagDescription(
        $"Deals {GameBalance.ThornsDamage} damage back when attacked by a monster",
        "A resilient figure unaffected by magical or energy-based assaults, standing firm against indirect or intangible threats.") },
    };

    public static MonsterTagDescription GetDescription(MonsterCard.Tag tag)
    {
        return Descriptions.TryGetValue(tag, out var desc) ? desc : new MonsterTagDescription("Unknown tag", "No description available.");
    }
}
