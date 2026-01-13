using UnityEngine;
using TMPro; // Required for TextMeshPro

public class ProofOfConceptButton : MonoBehaviour
{
    public TextMeshProUGUI buttonText; // Drag the TextMeshProUGUI from the Inspector

    public void ProofOfConceptButtonPressed()
    {
        // 6 monsters, +3/2
        var deckEffect = new BoostMonstersEffect(6, 3, 2);
        Debug.Log("CreatedDeckEffect");
        var player = PlayerManager.Instance.LocalHumanPlayer;
        player.PlayerState.SubmitDeckModification(deckEffect.EffectID);

        if (buttonText != null)
        {
            buttonText.text = "Effect Applied!";
        }
    }


}
