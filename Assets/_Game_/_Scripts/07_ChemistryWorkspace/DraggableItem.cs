using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Image image;
    [HideInInspector] public Transform parentAfterDrag;
    public ElementData elementData;
    public CompoundData compoundData;

    private void OnEnable()
    {
        if (elementData != null)
        {
            Setup(elementData);
        }
        else if (compoundData != null)
        {
            Setup(compoundData);
        }
    }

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

        Vector3 newPos = Input.mousePosition;

        if (parentAfterDrag != null)
        {
            // If the element belongs to the workspace, keep it inside the workspace bounds
            WorkspaceDropArea dropArea = parentAfterDrag.GetComponent<WorkspaceDropArea>();
            if (dropArea != null)
            {
                RectTransform workspaceRect = parentAfterDrag.GetComponent<RectTransform>();
                if (workspaceRect != null)
                {
                    Vector3[] corners = new Vector3[4];
                    workspaceRect.GetWorldCorners(corners);

                    // corners[0] is bottom-left, corners[2] is top-right
                    newPos.x = Mathf.Clamp(newPos.x, corners[0].x, corners[2].x);
                    newPos.y = Mathf.Clamp(newPos.y, corners[0].y, corners[2].y);
                }
            }
        }

        transform.position = newPos;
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
