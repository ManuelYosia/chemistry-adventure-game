using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(UnityEngine.UI.Image))]
public class WorkspaceDropArea : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        // Forward the drop event to the WorkspaceManager which has all the logic
        if (WorkspaceManager.Instance != null)
        {
            WorkspaceManager.Instance.OnDrop(eventData);
        }
    }
}
