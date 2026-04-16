using UnityEngine;



[CreateAssetMenu(fileName = "NewTask", menuName = "Scriptable Objects/TaskData")]
public class TaskData : ScriptableObject
{
    public enum TaskType { Submission, AnsweringQuestion, Exploration, Crafting }

    public TaskType type;

    [Header("HUD Settings")]
    public bool showTaskOnHUD = true;
    public string hudDescription;

    [Header("Sequence Settings")]
    public DialogueData onSuccessDialogue;
    public bool completesLevel;
}
