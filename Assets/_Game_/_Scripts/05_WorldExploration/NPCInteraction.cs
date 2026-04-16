using UnityEngine;

public class NPCInteraction : Interactable
{
    [Header("Level Configuration")]
    public LevelData levelData;

    [Header("NPC Settings")]
    public string interactableID = "Professor";
    public DialogueData defaultDialogue;

    public override bool RequiresActiveTask => false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {

            // Don't auto-trigger if dialogue is already running

            if (DialogueManager.Instance != null && DialogueManager.Instance.dialoguePanel.activeSelf) return;

            // Handle automatic submission when entering the trigger zone
            if (TaskManager.Instance.CurrentState == TaskState.Active)
            {
                TaskData current = TaskManager.Instance.CurrentTask;
                if (current != null && current.type == TaskData.TaskType.Submission)
                {
                    SubmissionTaskData submission = current as SubmissionTaskData;
                    if (submission != null && InventoryManager.Instance != null && InventoryManager.Instance.HasItem(submission.targetCompound))
                    {
                        Interact();
                    }
                }
            }
        }
    }

    public override void Interact()
    {
        if (levelData == null)
        {
            Debug.LogWarning("NPCInteraction: LevelData is missing on this NPC!");
            return;
        }

        // 1. Initial State: Start the level if no data exists
        if (TaskManager.Instance.CurrentLevelData == null)
        {
            TaskManager.Instance.InitializeLevel(levelData);

            if (TaskManager.Instance.CurrentTask == null)
            {
                Debug.LogWarning("NPCInteraction: Level started but 'initialTask' is null in LevelData SO!");
            }
        }

        // REVEAL: Officially start the HUD/Timer loop
        TaskManager.Instance.StartGameLoop();

        // 2. Current Task Logic
        TaskData current = TaskManager.Instance.CurrentTask;
        if (current == null)
        {
            ShowDefaultDialogue();
            return;
        }

        // 3. Handle specific Task Types
        switch (current.type)
        {
            case TaskData.TaskType.AnsweringQuestion:
                HandleQuestionTask(current as QuestionTaskData);
                break;

            case TaskData.TaskType.Submission:
                HandleSubmissionTask(current as SubmissionTaskData);
                break;

            case TaskData.TaskType.Exploration:
                HandleExplorationTask(current as ExplorationTaskData);
                break;

            default:
                ShowDefaultDialogue();
                break;
        }
    }

    private void HandleExplorationTask(ExplorationTaskData exploration)
    {
        if (exploration != null && (string.IsNullOrEmpty(exploration.targetInteractableID) || exploration.targetInteractableID == interactableID))
        {
            TaskManager.Instance.CompleteTask();
        }
        else
        {
            ShowDefaultDialogue();
        }
    }

    private void ShowDefaultDialogue()
    {
        if (defaultDialogue != null && DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(defaultDialogue);
        }
        else
        {
            ShowWaitingDialogue();
        }
    }

    private void HandleQuestionTask(QuestionTaskData questionTask)
    {
        if (questionTask == null || questionTask.question == null)
        {
            Debug.LogError("NPCInteraction: Current task is set to 'AnsweringQuestion' but Question asset is missing!");
            return;
        }

        if (QuizUI.Instance != null)
        {
            QuizUI.Instance.ShowQuiz(questionTask.question);
        }
        else
        {
            Debug.LogError("NPCInteraction: QuizUI instance is missing in the scene!");
        }
    }

    private void HandleSubmissionTask(SubmissionTaskData submission)
    {
        if (submission == null || submission.targetCompound == null)
        {
            Debug.LogError("NPCInteraction: Current task is set to 'Submission' but TargetCompound is missing!");
            return;
        }

        if (InventoryManager.Instance.HasItem(submission.targetCompound))
        {
            InventoryManager.Instance.RemoveItem(submission.targetCompound);
            TaskManager.Instance.CompleteTask();
        }
        else
        {
            ShowDefaultDialogue();

            string msg = "Please bring me " + submission.targetCompound.compoundName + "!";
            if (HUDManager.Instance != null) HUDManager.Instance.SetActionHint(msg);
        }
    }

    private void ShowWaitingDialogue()
    {
        if (HUDManager.Instance != null && TaskManager.Instance.CurrentTask != null)
        {
            string hint = "You are currently working on: " + TaskManager.Instance.CurrentTask.hudDescription;
            HUDManager.Instance.SetActionHint(hint);
        }
    }
}
