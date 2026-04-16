using UnityEngine;
using System;

public enum TaskState
{
    None,
    Active,
    Completed
}

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance;

    public TaskState CurrentState { get; private set; } = TaskState.None;
    public LevelData CurrentLevelData { get; private set; }
    public TaskData CurrentTask { get; private set; }
    public bool IsGameLoopStarted { get; private set; }

    public event Action<TaskData> OnTaskAssigned;
    public event Action OnTaskCompleted;
    public event Action OnLevelCompleted;
    public event Action OnGameLoopStarted;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void InitializeLevel(LevelData level)
    {
        if (level == null)
        {
            Debug.LogError("TaskManager: Cannot initialize level, LevelData is null!");
            return;
        }

        CurrentLevelData = level;
        CurrentState = TaskState.None;
        CurrentTask = null;
        IsGameLoopStarted = false; // Reset the loop start flag
        Debug.Log("TaskManager: Level Initialized: " + level.levelId);
        
        if (level.initialTask != null)
        {
            AssignTask(level.initialTask);
        }
        else
        {
            Debug.LogWarning("TaskManager: Level " + level.levelId + " initialized but has no 'initialTask' assigned!");
        }
    }

    public void AssignTask(TaskData task)
    {
        if (task == null) return;

        CurrentTask = task;
        CurrentState = TaskState.Active;
        
        OnTaskAssigned?.Invoke(task);
        
        Debug.Log("TaskManager: Task assigned: " + task.name);
    }
    
    public void StartGameLoop()
    {
        if (IsGameLoopStarted) return;
        
        IsGameLoopStarted = true;
        OnGameLoopStarted?.Invoke();
        Debug.Log("TaskManager: Game Loop Started (HUD/Timer Revealed)");
    }

    public void CompleteTask()
    {
        if (CurrentState != TaskState.Active)
        {
            Debug.LogWarning("TaskManager: Cannot complete task when no active task exists.");
            return;
        }

        TaskData completedTask = CurrentTask;
        CurrentState = TaskState.None;
        CurrentTask = null;
        
        OnTaskCompleted?.Invoke();
        Debug.Log("TaskManager: Task completed: " + (completedTask != null ? completedTask.name : "Unknown"));

        // AUTO-TRIGGER Success Dialogue
        if (completedTask != null && completedTask.onSuccessDialogue != null)
        {
            DialogueManager.Instance.StartDialogue(completedTask.onSuccessDialogue);
        }

        // Check if level should complete
        if (completedTask != null && completedTask.completesLevel)
        {
            CompleteLevel();
        }
    }

    public void CompleteLevel()
    {
        Debug.Log("TaskManager: Level Completed!");
        OnLevelCompleted?.Invoke();
    }

    public void ResetTask()
    {
        CurrentState = TaskState.None;
        CurrentLevelData = null;
        CurrentTask = null;
    }
}
