using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;


public class OnButtonSelected : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    public void OnDeselect(BaseEventData eventData)
    {
        transform.DOScale(1f, 0.075f);
    }

    public void OnSelect(BaseEventData eventData)
    {

        transform.DOScale(1.075f, 0.075f).SetEase(Ease.InOutQuad);

        MenuController.instance.LastCardSelected = gameObject;

        for (int i = 0; i < MenuController.instance.Cards.Count; i++)
        { 
            if (MenuController.instance.Cards[i] == gameObject)
            {
                MenuController.instance.LastSelectedIndex = i;
                return;
            }
        }
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        eventData.selectedObject = gameObject;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        eventData.selectedObject = null;

    }

   
}
