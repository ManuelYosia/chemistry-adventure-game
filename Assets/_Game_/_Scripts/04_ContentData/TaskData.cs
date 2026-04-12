using UnityEngine;

public enum TaskType { Submission, AnsweringQuestion, Exploration }

[CreateAssetMenu(fileName = "NewTask", menuName = "Scriptable Objects/TaskData")]
public class TaskData : ScriptableObject
{
    public int taskId;
    public TaskType type;

    [Header("HUD Settings")]
    public bool showTaskOnHUD = true;
    [TextArea(3, 5)] public string hudDescription;
    
    [Header("Submission Settings")]
    public CompoundData targetCompound;
    [TextArea(3, 5)] public string workspaceHint;
    public DialogueData successDialogue;
    
    [Header("Quiz Settings")]
    public QuestionData question;
}
