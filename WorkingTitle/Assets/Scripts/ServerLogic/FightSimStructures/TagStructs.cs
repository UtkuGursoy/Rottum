public enum TagActivationTiming
{
    BeforeCombat,
    AfterCombat,
    OnDeath,
    Spell,
    OnDamageCalculationDefender,
    OnDamageCalculationAttacker,
    Combat,
    MultipleTimings,
    OnDamageSurvived,
}

/// <summary>
///  Used to store information in Tag Processing
/// </summary>
public class CardLocation
{
    public ulong PlayerId;    // ID of the player owning this card, the Defender in Combat
    public int LaneIndex;     // Which lane the card is in
    public int ZoneIndex;     // Which zone within the lane
    public BattleCardInstance TagCard;  // The card the Tag is attached to

    public BattleCardInstance OtherCard;

    public bool AttackCancelled;
    public int damageTaken;

    public ActionType actionType;
    public TagActivationTiming timing;
}