using UnityEngine;

public class DeckSelectionButton : MonoBehaviour
{
    public void OnToDeckSelectionButtonPressed()
    {
        Debug.Log("ToDeckSelectionButton pressed, switching to Deck Selection scene.");
        PlayerManager.Instance.LocalHumanPlayer.ToDeckSelection();
        GameManager.Instance.DefaultDeck();
    }
}
