using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance;

    [Header("UI References")]
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI bonusText;
    [SerializeField] private TextMeshProUGUI actionHintText;

    [Header("Timer Settings")]
    [SerializeField] private Color normalColor = Color.green;
    [SerializeField] private Color warningColor = Color.yellow;
    [SerializeField] private Color criticalColor = Color.red;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (hudPanel != null) hudPanel.SetActive(false);
        if (actionHintText != null) actionHintText.text = "";

        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.OnTaskAssigned += HandleTaskAssigned;
            TaskManager.Instance.OnTaskCompleted += HandleTaskCompleted;
            TaskManager.Instance.OnGameLoopStarted += SyncCurrentTask;

            // Initial sync
            SyncCurrentTask();
        }

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueEnd += SyncCurrentTask;
        }
    }

    private void OnDestroy()
    {
        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.OnTaskAssigned -= HandleTaskAssigned;
            TaskManager.Instance.OnTaskCompleted -= HandleTaskCompleted;
            TaskManager.Instance.OnGameLoopStarted -= SyncCurrentTask;
        }

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueEnd -= SyncCurrentTask;
        }
    }

    public void SetActionHint(string text)
    {
        if (actionHintText != null)
        {
            actionHintText.text = text;
        }
    }

    private void HandleTaskAssigned(TaskData task)
    {
        if (task != null && task.showTaskOnHUD)
        {
            SetActionHint(task.hudDescription);
        }
        else
        {
            SetActionHint("");
        }
    }

    private void HandleTaskCompleted()
    {
        SetActionHint("");
    }

    private void SyncCurrentTask()
    {
        if (TaskManager.Instance != null && TaskManager.Instance.CurrentTask != null)
        {
            HandleTaskAssigned(TaskManager.Instance.CurrentTask);
        }
    }

    private void Update()
    {
        if (TaskManager.Instance == null || TimerManager.Instance == null) return;

        // Only show HUD when a task is active OR during a quiz, AND the game loop has officially started
        TaskState currentState = TaskManager.Instance.CurrentState;
        bool isQuizActive = QuizUI.Instance != null && QuizUI.Instance.IsQuizActive;
        bool shouldShow = (currentState == TaskState.Active || isQuizActive) && TaskManager.Instance.IsGameLoopStarted;
        
        if (hudPanel != null && hudPanel.activeSelf != shouldShow)
        {
            hudPanel.SetActive(shouldShow);
        }

        if (shouldShow)
        {
            UpdateTimerDisplay();
            UpdateBonusDisplay();
        }

        // Hide action hint when other panels are active
        bool isAnyPanelOpen = (DialogueManager.Instance != null && DialogueManager.Instance.dialoguePanel.activeSelf) ||
                               (WorkspaceManager.Instance != null && WorkspaceManager.Instance.IsWorkspaceActive) ||
                               (QuizUI.Instance != null && QuizUI.Instance.IsQuizActive) ||
                               (ResultUI.Instance != null && ResultUI.Instance.IsAnyPanelActive) ||
                               (PauseMenu.Instance != null && PauseMenu.Instance.IsPaused);

        if (actionHintText != null)
        {
            actionHintText.gameObject.SetActive(!isAnyPanelOpen);
        }
    }

    private void UpdateTimerDisplay()
    {
        if (TimerManager.Instance == null) return;
        
        if (timerText == null)
        {
            return;
        }

        float time = TimerManager.Instance.RemainingTime;
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);

        string timeStr = string.Format("{0:00}:{1:00}", minutes, seconds);
        timerText.text = timeStr;

        // Color coding
        if (time > 120) timerText.color = normalColor;
        else if (time > 60) timerText.color = warningColor;
        else timerText.color = criticalColor;

        // Pulse animation when under 60 seconds
        if (time <= 60 && time > 0)
        {
            float pulse = 1f + Mathf.PingPong(Time.time * 2f, 0.15f);
            timerText.transform.localScale = new Vector3(pulse, pulse, 1f);
        }
        else
        {
            timerText.transform.localScale = Vector3.one;
        }
    }

    private void UpdateBonusDisplay()
    {
        if (bonusText == null || ScoreManager.Instance == null) return;

        bonusText.text = "Bonus: " + ScoreManager.Instance.BonusPoints;
    }
}
