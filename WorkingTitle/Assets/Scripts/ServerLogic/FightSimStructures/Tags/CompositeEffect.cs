using System.Collections.Generic;
using System.Linq;

public class CompositeEffect : IMonsterTagEffect
{
    private readonly List<IMonsterTagEffect> effects;

    public CompositeEffect(params IMonsterTagEffect[] effects)
    {
        this.effects = effects.ToList();
    }

    // Always return a fake enum that "matches" any context
    public TagActivationTiming ActivationTiming => TagActivationTiming.MultipleTimings;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        var timing = location.timing;

        foreach (var effect in effects)
        {
            if (effect.ActivationTiming == timing)
            {
                effect.ApplyEffect(location, snapshot);
            }
        }
    }
}
