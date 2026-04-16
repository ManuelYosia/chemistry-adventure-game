using UnityEngine;

public class CombinerInteraction : Interactable
{
    [Header("Task Settings")]
    public string interactableID = "Combiner";

    public override void Interact()
    {
        if (WorkspaceManager.Instance != null)
        {
            WorkspaceManager.Instance.OpenWorkspace();

            if (TaskManager.Instance == null) return;

            TaskData currentToken = TaskManager.Instance.CurrentTask;
            if (currentToken != null && currentToken.type == TaskData.TaskType.Exploration)
            {
                ExplorationTaskData exploration = currentToken as ExplorationTaskData;
                if (exploration != null && exploration.targetInteractableID == interactableID)
                {
                    TaskManager.Instance.CompleteTask();
                }

            }
        }
    }
}
