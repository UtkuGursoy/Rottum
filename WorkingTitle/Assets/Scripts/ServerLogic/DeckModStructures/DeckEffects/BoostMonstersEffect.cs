using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;

public class BoostMonstersEffect : DeckEffect
{
    private int numMonsters;
    private int atkBoost;
    private int healthBoost;
    public int AtkBoost  => atkBoost;
    public int HealthBoost => healthBoost;

    public BoostMonstersEffect(int numMonsters, int atkBoost = 0, int healthBoost = 0)
    {
        this.numMonsters = numMonsters;
        this.atkBoost = atkBoost;
        this.healthBoost = healthBoost;
        RequiresTargetSelection = false;
        TargetSelectionAmount = numMonsters;

        EffectID = $"Boost_{numMonsters}_Monsters_{atkBoost}ATK_{healthBoost}HP";
        effectLabel = EffectLabel.BasicBoost;
        Description = GetDescription();
    }

    public override void Apply(PlayerState playerState,FixedStringListWrapper selectedCardIDs)
    {
        // Copy NetworkList to List to use LINQ
        List<CardData> deckCopy = new List<CardData>();
        foreach (var card in playerState.deck)
        {
            deckCopy.Add(card);
        }

        // Filter monsters, shuffle, and take numMonsters
        var monsters = deckCopy
            .Where(card => card.cardType == CardBase.CardType.Monster)
            .OrderBy(_ => UnityEngine.Random.value)
            .Take(numMonsters)
            .ToList();

        foreach (var card in monsters)
        {
            var updatedCard = card;
            if (atkBoost != 0)
                updatedCard.attack += atkBoost;

            if (healthBoost != 0)
                updatedCard.health += healthBoost;

            int index = playerState.deck.IndexOf(card);
            if (index >= 0)
            {
                playerState.deck[index] = updatedCard; // Update in NetworkList
            }
        }

        Debug.Log($"Applied effect: +{atkBoost} ATK, +{healthBoost} HP to {monsters.Count} monsters");
    }

    public override string GetDescription()
    {
        List<string> parts = new();
        if (atkBoost > 0) parts.Add($"+{atkBoost} ATK");
        if (healthBoost > 0) parts.Add($"+{healthBoost} HP");

        return $"Give {(atkBoost >= 0 ? "+" : "")}{atkBoost}/{(healthBoost >= 0 ? "+" : "")}{healthBoost} to {TargetSelectionAmount} random monsters.";

    }
}
