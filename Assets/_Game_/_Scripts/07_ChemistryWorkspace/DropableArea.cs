using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DropableArea : MonoBehaviour, IDropHandler
{
    private RectTransform _rectTransform;
    private Canvas _parentCanvas;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _parentCanvas = GetComponentInParent<Canvas>();
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedObject = eventData.pointerDrag;
        if (droppedObject == null) return;

        DraggableItem draggableItem = droppedObject.GetComponent<DraggableItem>();
        if (draggableItem == null) return;

        // Determine which camera to use for the RectangleContainsScreenPoint check.
        Camera cam = null;
        if (_parentCanvas != null && _parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            cam = _parentCanvas.worldCamera;

        // Only accept the drop if the pointer is inside this area's RectTransform.
        if (_rectTransform != null && RectTransformUtility.RectangleContainsScreenPoint(_rectTransform, eventData.position, cam))
        {
            draggableItem.parentAfterDrag = transform;
        }
        // Otherwise, leave the draggable's parentAfterDrag as it was set in OnBeginDrag so it will return to its original parent.
    }
}
