using UnityEngine;
using UnityEngine.EventSystems;

public class DropableSlot : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedObject = eventData.pointerDrag;
        DraggableItem draggableItem = droppedObject.GetComponent<DraggableItem>();
        draggableItem.parentAfterDrag = transform;
    }
}
