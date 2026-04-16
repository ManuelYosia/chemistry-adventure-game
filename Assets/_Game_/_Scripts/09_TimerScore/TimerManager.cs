using UnityEngine;
using System;

public class TimerManager : MonoBehaviour
{
    public static TimerManager Instance;

    public float RemainingTime { get; private set; }
    public float MaxTime { get; private set; }
    public bool IsRunning { get; private set; }
    public bool IsPaused { get; private set; }

    public event Action OnTimerStart;
    public event Action OnTimerStop;
    public event Action OnTimeUp;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Subscribe to TaskManager
        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.OnTaskAssigned += HandleTaskAssigned;
            TaskManager.Instance.OnGameLoopStarted += HandleGameLoopStarted;
        }

        // Subscribe to DialogueManager
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueStart += PauseTimer;
            DialogueManager.Instance.OnDialogueEnd += ResumeTimer;
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe safely
        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.OnTaskAssigned -= HandleTaskAssigned;
            TaskManager.Instance.OnGameLoopStarted -= HandleGameLoopStarted;
        }

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueStart -= PauseTimer;
            DialogueManager.Instance.OnDialogueEnd -= ResumeTimer;
        }
    }

    private void Update()
    {
        if (!IsRunning || IsPaused) return;

        if (RemainingTime > 0)
        {
            RemainingTime -= Time.deltaTime;

            if (RemainingTime <= 0)
            {
                RemainingTime = 0;
                IsRunning = false;
                OnTimeUp?.Invoke();
                Debug.Log("TimerManager: Time is up!");
            }
        }
    }

    private void HandleTaskAssigned(TaskData task)
    {
        // Only start timer automatically if the game loop has already started
        if (TaskManager.Instance.IsGameLoopStarted && !IsRunning && TaskManager.Instance.CurrentLevelData != null)
        {
            StartTimer(TaskManager.Instance.CurrentLevelData.timeLimit);
        }
    }

    private void HandleGameLoopStarted()
    {
        // Start timer when the loop officially starts (e.g. after first NPC talk)
        if (!IsRunning && TaskManager.Instance.CurrentLevelData != null)
        {
            StartTimer(TaskManager.Instance.CurrentLevelData.timeLimit);
        }
    }

    public void StartTimer(float duration)
    {
        MaxTime = duration;
        RemainingTime = duration;
        IsRunning = true;
        IsPaused = false;
        OnTimerStart?.Invoke();
        Debug.Log("TimerManager: Timer started with duration " + duration);
    }

    public void PauseTimer()
    {
        if (!IsRunning) return;
        IsPaused = true;
        Debug.Log("TimerManager: Timer paused.");
    }

    public void ResumeTimer()
    {
        if (!IsRunning) return;
        IsPaused = false;
        Debug.Log("TimerManager: Timer resumed.");
    }

    public void StopTimer()
    {
        IsRunning = false;
        OnTimerStop?.Invoke();
        Debug.Log("TimerManager: Timer stopped.");
    }

    public void AddTime(float seconds)
    {
        RemainingTime += seconds;
        Debug.Log("TimerManager: Added " + seconds + " seconds. New time: " + RemainingTime);
    }

    public void DeductTime(float seconds)
    {
        RemainingTime = Mathf.Max(0, RemainingTime - seconds);
        Debug.Log("TimerManager: Deducted " + seconds + " seconds. New time: " + RemainingTime);
    }
}
