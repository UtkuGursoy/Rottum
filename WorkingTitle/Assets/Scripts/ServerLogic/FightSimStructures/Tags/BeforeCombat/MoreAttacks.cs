public class MoreAttacks : IMonsterTagEffect
{
    private readonly int attackIncrement;

    public MoreAttacks(int attackIncrement)
    {
        this.attackIncrement = attackIncrement;
    }

    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        var card = location.TagCard;
        card.attacksLeft += attackIncrement;

        /// No Log Required, just add/remove another attack
    }
}