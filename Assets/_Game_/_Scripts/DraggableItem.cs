using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Image image;
    [HideInInspector] public Transform parentAfterDrag;
    public ElementData elementData;
    public CompoundData compoundData;

    public void Setup(ElementData data)
    {
        elementData = data;
        compoundData = null;
        image.sprite = data.icon;
    }

    public void Setup(CompoundData data)
    {
        compoundData = data;
        elementData = null;
        image.sprite = (data.icon != null) ? data.icon : null;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // Only allow Left or Right click drags
        if (eventData.button != PointerEventData.InputButton.Left && 
            eventData.button != PointerEventData.InputButton.Right) return;

        Debug.Log("Begin Drag with " + eventData.button);
        parentAfterDrag = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left && 
            eventData.button != PointerEventData.InputButton.Right) return;

        Debug.Log("Dragging");
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left && 
            eventData.button != PointerEventData.InputButton.Right) return;

        Debug.Log("End Drag");
        transform.SetParent(parentAfterDrag);
        image.raycastTarget = true;
    }

}
