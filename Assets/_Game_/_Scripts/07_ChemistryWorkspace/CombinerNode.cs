using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CombinerNode : MonoBehaviour, IPointerDownHandler
{
    public ElementData elementData { get; private set; }
    private Image mainImage;

    private void Awake()
    {
        mainImage = GetComponent<Image>();
    }

    public void Setup(ElementData data)
    {
        elementData = data;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            WorkspaceManager.Instance.OnNodeRightClick(this);
        }
        else if (eventData.button == PointerEventData.InputButton.Left)
        {
            WorkspaceManager.Instance.OnNodeLeftClick(this);
        }
        else if (eventData.button == PointerEventData.InputButton.Middle)
        {
            WorkspaceManager.Instance.RemoveNode(this);
        }
    }

    public void SetStabilityHighlight(bool isStable)
    {
        if (mainImage == null) mainImage = GetComponent<Image>();
        mainImage.color = isStable ? Color.white : Color.red;
    }
}
