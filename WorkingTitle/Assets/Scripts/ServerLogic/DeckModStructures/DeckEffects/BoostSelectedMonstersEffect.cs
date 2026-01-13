using System.Linq;
using UnityEngine;
using System.Collections.Generic;
using Unity.Collections;

public class BoostSelectedMonstersEffect : DeckEffect
{
    private int atkBoost;
    private int healthBoost;
    public int AtkBoost  => atkBoost;
    public int HealthBoost => healthBoost;

    public BoostSelectedMonstersEffect(int numMonsters, int atkBoost = 0, int healthBoost = 0)
    {
        this.atkBoost = atkBoost;
        this.healthBoost = healthBoost;
        EffectID = $"BoostSelected_{numMonsters}_Monsters_{atkBoost}ATK_{healthBoost}Health";
        effectLabel = EffectLabel.SelectedBoost;
        Description = GetDescription();
        RequiresTargetSelection = true;
        TargetSelectionAmount = numMonsters;
    }


    // Apply with selected card IDs - the main intended usage
    public override void Apply(PlayerState playerState, FixedStringListWrapper selectedCardIDs)
    {
        var deck = playerState.deck;

        foreach (var id in selectedCardIDs.Items)
        {
            // Find index of card with matching CardID
            int index = DeckUtils.FindCardIndexInDeckByInstanceID(deck, id.ToString());
            if (index >= 0)
            {
                // Modify a copy (struct!) then assign back to persist change
                CardData updated = deck[index];
                updated.attack += atkBoost;
                updated.health += healthBoost;
                deck[index] = updated;
            }
            else
            {
                Debug.LogWarning($"CardID {id} not found in player's deck.");
            }
        }

        Debug.Log($"Boosted {selectedCardIDs.Count} selected monsters by +{atkBoost} ATK");
    }


    public override string GetDescription()
    {
        return $"Give {(atkBoost >= 0 ? "+" : "")}{atkBoost}/{(healthBoost >= 0 ? "+" : "")}{healthBoost} to {TargetSelectionAmount} selected monsters.";
    }
}
