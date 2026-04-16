using UnityEngine;

[CreateAssetMenu(fileName = "NewCraftingTask", menuName = "Scriptable Objects/CraftingTaskData")]
public class CraftingTaskData : TaskData
{
    [Header("Crafting Settings")]
    public CompoundData targetCompound;
    [TextArea(3, 5)] public string workspaceHint;

    private void Reset()
    {
        type = TaskType.Crafting;
    }
}
