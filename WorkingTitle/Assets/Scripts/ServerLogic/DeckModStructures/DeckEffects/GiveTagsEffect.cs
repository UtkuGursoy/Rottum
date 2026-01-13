using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;

public class GiveTagsEffect : DeckEffect
{
    private int numMonsters;
    private MonsterCard.Tag tagToApply;
    public MonsterCard.Tag TagToApply => tagToApply;

    public GiveTagsEffect(int numMonsters, MonsterCard.Tag tagToApply)
    {
        this.numMonsters = numMonsters;
        this.tagToApply = tagToApply;
        RequiresTargetSelection = false;
        TargetSelectionAmount = numMonsters;

        EffectID = $"GiveTag_{numMonsters}_Monsters_{tagToApply}";
        effectLabel = EffectLabel.BasicTagApply;
        Description = GetDescription();
    }

    public override void Apply(PlayerState playerState, FixedStringListWrapper selectedCardIDs)
    {
        List<CardData> deckCopy = new List<CardData>();
        foreach (var card in playerState.deck)
        {
            deckCopy.Add(card);
        }

        var monsters = deckCopy
            .Where(card => card.cardType == CardBase.CardType.Monster)
            .OrderBy(_ => UnityEngine.Random.value)
            .Take(numMonsters)
            .ToList();

        foreach (var card in monsters)
        {
            var updatedCard = card;

            if (updatedCard.monsterTagCount < 5)
            {
                switch (updatedCard.monsterTagCount)
                {
                    case 0: updatedCard.monsterTag0 = tagToApply; break;
                    case 1: updatedCard.monsterTag1 = tagToApply; break;
                    case 2: updatedCard.monsterTag2 = tagToApply; break;
                    case 3: updatedCard.monsterTag3 = tagToApply; break;
                    case 4: updatedCard.monsterTag4 = tagToApply; break;
                }

                updatedCard.monsterTagCount++;
            }

            int index = DeckUtils.FindCardIndexInDeckByInstanceID(playerState.deck, card.instanceID.ToString());
            if (index >= 0)
            {
                playerState.deck[index] = updatedCard;
            }
        }

        Debug.Log($"Gave tag [{tagToApply}] to {monsters.Count} monsters");
    }

    public override string GetDescription()
    {
        return $"Give {tagToApply} to {TargetSelectionAmount} random monsters.";
    }
}
