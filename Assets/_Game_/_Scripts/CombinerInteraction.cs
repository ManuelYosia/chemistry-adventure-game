using UnityEngine;

public class CombinerInteraction : Interactable
{
    public override void Interact()
    {
        if (WorkspaceManager.Instance != null)
        {
            WorkspaceManager.Instance.OpenWorkspace();
        }
    }
}
