using System.Collections.Generic;
using UnityEngine;
using Unity.Collections;

public class GiveSelectedTagsEffect : DeckEffect
{
    private MonsterCard.Tag tagToApply;

    public MonsterCard.Tag TagToApply => tagToApply;

    public GiveSelectedTagsEffect(int numMonsters, MonsterCard.Tag tagToApply)
    {
        this.tagToApply = tagToApply;
        EffectID = $"GiveSelected_{numMonsters}_Monsters_Tag_{tagToApply}";
        effectLabel = EffectLabel.SelectedTagApply;
        RequiresTargetSelection = true;
        Description = GetDescription();
        TargetSelectionAmount = numMonsters;
    }

    public override void Apply(PlayerState playerState, FixedStringListWrapper selectedCardIDs)
    {
        Debug.Log("About to give tags, this is the deck");
        DeckUtils.PrintDeck(playerState.deck);
        var deck = playerState.deck;

        if (selectedCardIDs.Count == 0)
        {
            Debug.LogWarning("No cards selected for GiveSelectedTagsEffect.");
            return;
        }

        foreach (var id in selectedCardIDs.Items)
        {
            string cardID = id.ToString();
            int index = DeckUtils.FindCardIndexInDeckByInstanceID(deck, cardID);
            if (index < 0)
            {
                Debug.LogWarning($"CardID {cardID} not found in player's deck.");
                continue;
            }

            CardData updated = deck[index];

            if (updated.monsterTagCount < 5)
            {
                switch (updated.monsterTagCount)
                {
                    case 0: updated.monsterTag0 = tagToApply; break;
                    case 1: updated.monsterTag1 = tagToApply; break;
                    case 2: updated.monsterTag2 = tagToApply; break;
                    case 3: updated.monsterTag3 = tagToApply; break;
                    case 4: updated.monsterTag4 = tagToApply; break;
                }
                updated.monsterTagCount++;
            }
            else
            {
                Debug.LogWarning($"Card {cardID} already has max monster tags.");
            }

            deck[index] = updated;
        }

        Debug.Log($"Gave tag [{tagToApply}] to {selectedCardIDs.Count} selected monsters");
        DeckUtils.PrintDeck(playerState.deck);
    }

    public override string GetDescription()
    {
        return $" Give {tagToApply} to {TargetSelectionAmount} selected monsters.";
    }
}
