using UnityEngine;
using UnityEngine.UI;
using TMPro; // Only if you're using TMP

public class ClassSelectionButton : MonoBehaviour
{
    public CardBase.CardClass classToChoose = CardBase.CardClass.Neutral; // Set in Inspector
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnClickChooseClass);
        }
    }

    private void OnClickChooseClass()
    {
        var localPlayer = PlayerManager.Instance?.LocalHumanPlayer;
        if (localPlayer != null)
        {
            localPlayer.ChooseClass(classToChoose);
            ClassManager.Instance.ChangeClass();
        }
        else
        {
            Debug.LogWarning("Local human player not found!");
        }
    }
}