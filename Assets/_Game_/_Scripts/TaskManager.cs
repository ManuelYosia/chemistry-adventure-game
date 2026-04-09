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
    public int CurrentQuestionIndex { get; private set; } = 0;

    public QuestionData CurrentQuestion => (CurrentLevelData != null && CurrentQuestionIndex < CurrentLevelData.questions.Count) 
        ? CurrentLevelData.questions[CurrentQuestionIndex] 
        : null;

    public event Action<LevelData> OnTaskAssigned;
    public event Action OnTaskCompleted;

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

    /// <summary>
    /// Assigns a new task based on LevelData. Transitions state from None to Active.
    /// </summary>
    public void AssignTask(LevelData level)
    {
        if (CurrentState != TaskState.None)
        {
            Debug.LogWarning("TaskManager: Cannot assign task when state is not None. Current state: " + CurrentState);
            return;
        }

        CurrentLevelData = level;
        CurrentState = TaskState.Active;
        OnTaskAssigned?.Invoke(level);
        Debug.Log("TaskManager: Task assigned for level " + level.levelId);
    }

    /// <summary>
    /// Completes the current active task. Transitions state from Active to Completed.
    /// </summary>
    public void CompleteTask()
    {
        if (CurrentState != TaskState.Active)
        {
            Debug.LogWarning("TaskManager: Cannot complete task when no active task exists. Current state: " + CurrentState);
            return;
        }

        CurrentState = TaskState.Completed;
        OnTaskCompleted?.Invoke();
        Debug.Log("TaskManager: Task completed.");
    }

    /// <summary>
    /// Resets the task state for the current scene.
    /// </summary>
    public void ResetTask()
    {
        CurrentState = TaskState.None;
        CurrentLevelData = null;
    }
}
