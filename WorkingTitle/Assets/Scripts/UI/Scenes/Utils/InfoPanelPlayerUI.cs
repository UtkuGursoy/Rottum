using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InfoPanelPlayerUI : MonoBehaviour
{

    [Header("UI References")]
    [SerializeField] private TMP_Text deckCountText   = null;  // Deck Count
    [SerializeField] private TMP_Text drawnNextText   = null;  // Drawn Next
    [SerializeField] private TMP_Text graveCountText   = null;  // Drawn Next
    [SerializeField] private Image classImage;  // Avatar Image of the Class

    public void SetData(
        int    graveCount,
        string className,
        int    deckCount,
        int    drawnNext
    )
    {   
        if (drawnNextText != null) drawnNextText.text = $"{drawnNext}";
        if (deckCountText != null) deckCountText.text = $"{deckCount}";
        if (graveCountText != null) graveCountText.text = $"{graveCount}";
        if (classImage != null)
        {
            classImage.sprite = Resources.Load<Sprite>("ClassSelectionSprites/" + className);
        }

    }
}
