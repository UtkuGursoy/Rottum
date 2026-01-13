using UnityEngine;
using System;
using System.Collections.Generic;
using TMPro;

public class TagTutorialSpawner : MonoBehaviour
{
    public enum TagCategory { Monster, Spell }

    [Serializable]
    private struct TagEntry
    {
        [Tooltip("Drag in the GameObject that has the TagHoverHandler on it")]
        public TagHoverHandler handler;

        [Tooltip("Is this a Monster tag or a Spell effect?")]
        public TagCategory category;

        [Tooltip("Which MonsterCard.Tag to show (if Category == Monster)")]
        public MonsterCard.Tag monsterTag;

        [Tooltip("Which SpellCard.SpellEffect to show (if Category == Spell)")]
        public SpellCard.SpellEffect spellEffect;

        [Tooltip("Optional: the number to display under a spell tag")]
        public int spellNumber;

        [Tooltip("Optional TMP_Text for displaying the spell number")]
        public TMP_Text spellNumberText;
    }

    [Header("Assign as many tag slots as you need")]
    [SerializeField] private List<TagEntry> tagEntries = new List<TagEntry>();

    void OnEnable()
    {
        foreach (var entry in tagEntries)
        {
            if (entry.handler == null) continue;

            // ensure the handler GameObject & component are enabled
            entry.handler.gameObject.SetActive(true);
            entry.handler.enabled = true;

            // pick rawName & toggle number text
            string rawName;
            if (entry.category == TagCategory.Monster)
            {
                rawName = entry.monsterTag.ToString();
                entry.spellNumberText?.gameObject.SetActive(false);
            }
            else
            {
                rawName = entry.spellEffect.ToString();
                if (entry.spellNumberText != null)
                {
                    entry.spellNumberText.text = entry.spellNumber.ToString();
                    entry.spellNumberText.gameObject.SetActive(true);
                }
            }

            entry.handler.SetTag(rawName);
        }
    }
}
