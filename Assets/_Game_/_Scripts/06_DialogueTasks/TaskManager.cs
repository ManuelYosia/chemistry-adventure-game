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

    public event Action<TaskData> OnTaskAssigned;
    public event Action OnTaskCompleted;
    public event Action OnLevelCompleted;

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
        CurrentLevelData = level;
        CurrentState = TaskState.None;
        CurrentTask = null;
        Debug.Log("TaskManager: Level Initialized: " + level.levelId);
    }

    public void AssignTask(TaskData task)
    {
        if (task == null) return;

        CurrentTask = task;
        CurrentState = TaskState.Active;
        
        OnTaskAssigned?.Invoke(task);
        
        Debug.Log("TaskManager: Task assigned: " + task.name);
    }

    public void CompleteTask()
    {
        if (CurrentState != TaskState.Active)
        {
            Debug.LogWarning("TaskManager: Cannot complete task when no active task exists.");
            return;
        }

        TaskData completedTask = CurrentTask;
        CurrentState = TaskState.None; // Reset to none so a new task can be assigned
        CurrentTask = null;
        
        OnTaskCompleted?.Invoke();
        Debug.Log("TaskManager: Task completed: " + (completedTask != null ? completedTask.name : "Unknown"));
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
