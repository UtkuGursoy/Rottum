using System;
using Unity.Collections;
using Unity.Netcode;
using System.Collections.Generic;

public enum EffectLabel
{
    BasicBoost,
    SelectedBoost,
    BasicTagApply,
    SelectedTagApply,
}

[Serializable]
public abstract class DeckEffect
{
    public string EffectID;
    public EffectLabel effectLabel;
    public string Description;

    public bool RequiresTargetSelection;
    public int TargetSelectionAmount;

    public abstract void Apply(PlayerState playerState, FixedStringListWrapper selectedCardIDs);

    public DeckEffectData ToData()
    {
        return new DeckEffectData
        {
            EffectID = EffectID,
            Label = effectLabel.ToString(),
            Description = Description,
            RequiresTargetSelection = RequiresTargetSelection,
            TargetSelectionAmount = TargetSelectionAmount
        };
    }

    public virtual string GetDescription()
    {
        return "Description not set";
    }
}
