using UnityEngine;
using System;
using System.Collections.Generic;

public class TutorialCardSpawner : MonoBehaviour
{
    [Serializable]
    private struct CardEntry
    {
        [Tooltip("The UI component that will display this card")]
        public CardUIDeckSelection ui;

        [Tooltip("Assign the MonsterCard or SpellCard asset here")]
        public CardBase cardAsset;
    }

    [Header("Drag in your UI slots and the corresponding SO assets")]
    [SerializeField] private List<CardEntry> cardEntries = new List<CardEntry>();

    void Awake()
    {
        foreach (var entry in cardEntries)
        {
            if (entry.ui == null)
            {
                Debug.LogError("TutorialCardSpawner: UI slot is null.");
                continue;
            }

            if (entry.cardAsset == null)
            {
                Debug.LogError($"TutorialCardSpawner: cardAsset is null for UI '{entry.ui.name}'.");
                continue;
            }

            switch (entry.cardAsset)
            {
                case MonsterCard m:
                    entry.ui.SetFromScriptable(m);
                    break;

                case SpellCard s:
                    entry.ui.SetFromScriptable(s);
                    break;

                default:
                    Debug.LogError($"TutorialCardSpawner: Unsupported asset type '{entry.cardAsset.GetType()}'");
                    break;
            }
        }
    }
}
