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
    }

    private void Update()
    {
        if (TaskManager.Instance == null || TimerManager.Instance == null) return;

        // Only show HUD when a task is active
        TaskState currentState = TaskManager.Instance.CurrentState;
        bool shouldShow = currentState == TaskState.Active;
        
        if (hudPanel != null && hudPanel.activeSelf != shouldShow)
        {
            hudPanel.SetActive(shouldShow);
        }

        if (shouldShow)
        {
            UpdateTimerDisplay();
            UpdateBonusDisplay();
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
    }

    private void UpdateBonusDisplay()
    {
        if (bonusText == null || ScoreManager.Instance == null) return;

        bonusText.text = "Bonus: " + ScoreManager.Instance.BonusPoints;
    }
}
