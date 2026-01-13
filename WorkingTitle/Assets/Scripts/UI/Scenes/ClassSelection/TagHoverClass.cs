// TagHoverClass.cs
using UnityEngine;
using UnityEngine.EventSystems;

public class TagHoverClass : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [HideInInspector] public int index;
    public void OnPointerEnter(PointerEventData _) => ClassManager.Instance.ShowTagByIndex(index);
    public void OnPointerExit(PointerEventData _) => ClassManager.Instance.ResetInfo();
}
