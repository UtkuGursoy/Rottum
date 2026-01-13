using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ClassIntroSoundPlayer : MonoBehaviour, IPointerClickHandler
{
    public CardBase.CardClass selectedClass;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayIntro(selectedClass);
        }
    }
}