using UnityEngine;

public class TaskInteractable : Interactable
{
    [Header("Task Settings")]
    public string interactableID;
    
    public override void Interact()
    {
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
