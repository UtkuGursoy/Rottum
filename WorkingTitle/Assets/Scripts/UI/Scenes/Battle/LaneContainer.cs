using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Just a “tag‐like” component so dropped cards can detect this is a valid lane.
/// </summary>
public class LaneContainer : MonoBehaviour, IDropHandler
{
    
    public void OnDrop(PointerEventData eventData)
    {
        // We leave this empty. The CardUI’s OnEndDrag will check if the drop target has a LaneContainer
        // (by looking at eventData.pointerEnter or by doing a raycast). 
        // But having this IDropHandler on the GameObject ensures Unity’s UI system will register it
        // as a valid drop target, so that pointerEnter gets set correctly.
    }
}
