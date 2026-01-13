using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class DeckEffectSelectionUI : MonoBehaviour
{
    [System.Serializable]
    public class EffectButton
    {
        public Button button;
        public TMP_Text label;
    }

    [SerializeField] private List<EffectButton> effectButtons;

    private PlayerState playerState;

    public void SetOptions(DeckEffectData[] effectOptions, PlayerState incomingPlayerState)
    {
        playerState = incomingPlayerState;
        Debug.Log($"There are {effectButtons.Count} effect buttons");

        for (int i = 0; i < effectButtons.Count; i++)
        {
            if (i >= effectOptions.Length)
            {
                effectButtons[i].button.gameObject.SetActive(false);
                continue;
            }

            var option = effectOptions[i];
            var button = effectButtons[i];

            button.label.text = option.Description;
            Debug.Log($"Setting button {i} label text to: {option.Description}");

            string effectIDCopy = option.EffectID; // Prevent closure bug

            button.button.onClick.RemoveAllListeners();
            button.button.onClick.AddListener(() =>
            {
                Debug.Log($"Selected effect: {effectIDCopy}");
                playerState.SubmitDeckModification(effectIDCopy);
                HideUI();
            });
        }
    }

    private void HideUI()
    {
        gameObject.SetActive(false);
    }

    
}
