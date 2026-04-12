using UnityEngine;

public class NPCInteraction : Interactable
{
    [Header("Level Configuration")]
    public LevelData levelData;

    private bool hasInteracted = false;

    private void Start()
    {
        // Subscribe to dialogue end to assign the task
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueEnd += HandleDialogueEnd;
        }
    }

    private void OnDestroy()
    {
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueEnd -= HandleDialogueEnd;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Auto-trigger interaction when player enters the trigger zone
        if (collision.CompareTag("Player") && !hasInteracted)
        {
            // Guards: Skip if a task is already active or dialogue is already playing
            if (TaskManager.Instance != null && TaskManager.Instance.CurrentState != TaskState.None) return;
            if (DialogueManager.Instance != null && DialogueManager.Instance.dialoguePanel.activeSelf) return;

            Interact();
        }
    }

    public override void Interact()
    {
        if (levelData == null || levelData.dialogueData == null)
        {
            Debug.LogWarning("NPCInteraction: LevelData or DialogueData is missing!");
            return;
        }

        Debug.Log("NPCInteraction: Starting interaction for level " + levelData.levelId);
        DialogueManager.Instance.StartDialogue(levelData.dialogueData);
        hasInteracted = true;
    }

    private void HandleDialogueEnd()
    {
        // Check if this was the interaction that just ended
        if (hasInteracted && TaskManager.Instance != null && TaskManager.Instance.CurrentState == TaskState.None)
        {
            Debug.Log("NPCInteraction: Dialogue ended, assigning task for level " + levelData.levelId);
            TaskManager.Instance.AssignTask(levelData);
        }
    }
}
