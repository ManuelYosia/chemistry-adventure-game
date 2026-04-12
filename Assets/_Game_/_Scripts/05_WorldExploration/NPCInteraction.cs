using UnityEngine;

public class NPCInteraction : Interactable
{
    [Header("Level Configuration")]
    public LevelData levelData;

    public override bool RequiresActiveTask => false;

    private bool hasInteracted = false;

    private void Start()
    {
        // No longer need to subscribe because DialogueManager handles task assignments automatically.
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Don't auto-trigger if dialogue is already running
            if (DialogueManager.Instance != null && DialogueManager.Instance.dialoguePanel.activeSelf) return;

            // 1. Initial interaction (starts level)
            if (!hasInteracted && TaskManager.Instance.CurrentState == TaskState.None)
            {
                Interact();
            }
            // 2. Returning with completed item (automatic submission)
            else if (TaskManager.Instance.CurrentState == TaskState.Active)
            {
                TaskData current = TaskManager.Instance.CurrentTask;
                if (current != null && current.type == TaskType.Submission && InventoryManager.Instance != null && InventoryManager.Instance.HasItem(current.targetCompound))
                {
                    Interact();
                }
            }
        }
    }

    public override void Interact()
    {
        if (levelData == null) return;

        if (TaskManager.Instance.CurrentState == TaskState.None)
        {
            if (!hasInteracted && levelData.dialogueData != null)
            {
                Debug.Log("NPCInteraction: Starting initial interaction for level " + levelData.levelId);
                TaskManager.Instance.InitializeLevel(levelData);
                DialogueManager.Instance.StartDialogue(levelData.dialogueData);
                hasInteracted = true;
            }
            return;
        }

        TaskData current = TaskManager.Instance.CurrentTask;
        if (current == null) return;

        if (current.type == TaskType.AnsweringQuestion && current.question != null)
        {
            if (QuizUI.Instance != null)
            {
                QuizUI.Instance.ShowQuiz(current.question);
            }
        }
        else if (current.type == TaskType.Submission)
        {
            if (InventoryManager.Instance.HasItem(current.targetCompound))
            {
                Debug.Log("NPCInteraction: Correct Compound submitted!");
                InventoryManager.Instance.RemoveItem(current.targetCompound);
                
                if (current.successDialogue != null && DialogueManager.Instance != null)
                {
                    DialogueManager.Instance.StartDialogue(current.successDialogue);
                }
                
                TaskManager.Instance.CompleteTask();
            }
            else
            {
                string msg = "Please bring me " + (current.targetCompound != null ? current.targetCompound.compoundName : "the compound") + "!";
                if (HUDManager.Instance != null) HUDManager.Instance.SetActionHint(msg);
                Debug.Log("NPCInteraction: Missing target compound.");
            }
        }
    }
}
