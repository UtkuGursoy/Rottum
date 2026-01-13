using System.Collections.Generic;

public static class GameBalance
{
    // ───── ChallengerEffect ─────
    public const int ChallengerBuffAttack = 4;
    public const int ChallengerBuffHealth = 4;

    // ───── CooperativeEffect ─────
    public const int CooperativeBuffAttack = 3;
    public const int CooperativeBuffHealth = 4;

    // ───── HarbingerEffect ─────
    public const int HarbingerDamage = 5;

    // ───── OverstuffedEffect ─────
    public const int OverstuffedBuffAttack = 5;
    public const int OverstuffedBuffHealth = 5;

    // ───── PositionAbandonedEffect ─────
    public const int PositionAbandonedBuffAttack = 10;
    public const int PositionAbandonedBuffHealth = 10;

    // ───── PositionEffect ─────
    public const int PositionBuffAttack = 3;
    public const int PositionBuffHealth = 3;

    // ───── RallyEffect ─────
    public const int RallyTokenAttack = 1;
    public const int RallyTokenHealth = 1;
    public const string RallyTokenName = "Pigeon";

    // ───── SanctuaryEffect ─────
    public const int SanctuaryBuffAttack = 5;
    public const int SanctuaryBuffHealth = 5;

    // ───── SeasonEffect ─────
    public const int SeasonSpellImprovementIncrease = 10;

    // ───── StinkyEffect ─────
    public const int StinkyBuffAttack = 4;
    public const int StinkyBuffHealth = 3;

    // ───── RegrowthEffect ─────
    public const int RegrowthHealingAmount = 5;

    // ───── NestledEffect ─────
    public const int NestledDamageReductionPerNeighbor = 4;

    // ───── SlipperyEffect ─────
    public const int SlipperyAttackReduction = 5;

    // ───── ThornsEffect ─────
    public const int ThornsDamage = 8;

    // ───── EnrageEffect ─────
    public const int EnrageAttackBuff = 10;

    // ───── DeathburstEffect ─────
    public const int DeathburstPlayerDamage = 7;

    // ───── BoardCountBonus #Cards, (atkboost, healthboost) ─────
    public static readonly Dictionary<int, (int attack, int health)> BoardCountBuffTable = new()
    {
        { 1, (30, 30) },
        { 2, (12, 12) },
        { 3, (2, 2) },
        { 4, (6, 6) },
        { 5, (10, 10) },
        { 6, (7, 7) },
        // Fill in whatever logic fits your game
    };
}