using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    public bool IsOccupied => transform.childCount > 0;

    public void OnDrop(PointerEventData eventData)
    {
        if (IsOccupied) return;

        GameObject droppedObject = eventData.pointerDrag;
        if (droppedObject == null) return;

        DraggableItem draggableItem = droppedObject.GetComponent<DraggableItem>();
        if (draggableItem != null)
        {
            draggableItem.parentAfterDrag = transform;
        }
    }
}
