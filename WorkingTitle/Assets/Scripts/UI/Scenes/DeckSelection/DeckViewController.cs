using UnityEngine;
using UnityEngine.UI;

public class DeckViewController : MonoBehaviour
{
    [Header("UI Panels")]
    [Tooltip("Your Scroll View panel")]
    [SerializeField] private GameObject scrollView;

    [Header("Buttons")]
    [Tooltip("The button you click to open the deck")]
    [SerializeField] private Button   deckButton;
    [Tooltip("The button you click to go back")]
    [SerializeField] private Button   goBackButton;

    void Awake()
    {
        scrollView.SetActive(false);
        goBackButton.gameObject.SetActive(false);
        deckButton.gameObject.SetActive(true);

        // wire up the clicks
        deckButton   .onClick.AddListener( ShowDeckView );
        goBackButton .onClick.AddListener( HideDeckView );
    }

    private void ShowDeckView()
    {
        scrollView  .SetActive(true);
        scrollView.transform.SetAsLastSibling();
        goBackButton.gameObject.SetActive(true);
        deckButton  .gameObject.SetActive(false);
    }

    private void HideDeckView()
    {
        scrollView  .SetActive(false);
        goBackButton.gameObject.SetActive(false);
        deckButton  .gameObject.SetActive(true);
    }
}
