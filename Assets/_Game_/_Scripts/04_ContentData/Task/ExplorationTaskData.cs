using UnityEngine;

[CreateAssetMenu(fileName = "NewExplorationTask", menuName = "Scriptable Objects/ExplorationTaskData")]
public class ExplorationTaskData : TaskData
{
    [Header("Exploration Settings")]
    public string targetInteractableID;
    [TextArea(3, 5)] public string explorationHint;

    private void Reset()
    {
        type = TaskType.Exploration;
    }
}
