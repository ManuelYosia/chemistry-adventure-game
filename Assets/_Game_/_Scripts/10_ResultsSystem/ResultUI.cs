using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultUI : MonoBehaviour
{
    public static ResultUI Instance;

    [Header("Panels")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;

    public bool IsAnyPanelActive => (winPanel != null && winPanel.activeSelf) || (losePanel != null && losePanel.activeSelf);
    public bool IsWinPanelActive => winPanel != null && winPanel.activeSelf;
    public bool IsLosePanelActive => losePanel != null && losePanel.activeSelf;

    [Header("Win Panel Details")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timeBonusText;
    [SerializeField] private GameObject[] starIcons; // Array of 3 stars

    [Header("Buttons")]
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button retryButton;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        // Subscribe to relevant events
        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.OnTimeUp += ShowLosePanel;
        }
    }

    private void OnDestroy()
    {
        if (TimerManager.Instance != null) TimerManager.Instance.OnTimeUp -= ShowLosePanel;
    }

    public void ShowWinPanel()
    {
        if (winPanel == null) return;


        Debug.Log("ResultUI: Level Completed - Showing Win Panel");
        winPanel.SetActive(true);
        losePanel.SetActive(false);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("CompletedSFX");
        }

        // Freeze player
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null) player.SetFrozen(true);


        // Populate scores
        if (ScoreManager.Instance != null)
        {
            int earnedStars = ScoreManager.Instance.Stars;
            scoreText.text = "Score: " + ScoreManager.Instance.FinalScore;

            // Update star icons
            if (starIcons != null && starIcons.Length > 0)
            {
                for (int i = 0; i < starIcons.Length; i++)
                {
                    if (starIcons[i] != null)
                    {
                        starIcons[i].SetActive(i < earnedStars);
                    }
                }
            }
        }

        if (TimerManager.Instance != null)
        {
            timeBonusText.text = "Time Left: " + Mathf.FloorToInt(TimerManager.Instance.RemainingTime) + "s";
        }
    }

    public void ShowLosePanel()
    {
        if (losePanel == null) return;

        Debug.Log("ResultUI: Out of time - Showing Lose Panel");

        // Explicitly close other UI panels to ensure Lose Panel is visible and not blocked

        if (QuizUI.Instance != null && QuizUI.Instance.IsQuizActive)
        {
            QuizUI.Instance.CloseQuiz();
        }
        if (WorkspaceManager.Instance != null && WorkspaceManager.Instance.IsWorkspaceActive)
        {
            WorkspaceManager.Instance.CloseWorkspace();
        }
        if (DialogueManager.Instance != null && DialogueManager.Instance.dialoguePanel != null && DialogueManager.Instance.dialoguePanel.activeSelf)
        {
            DialogueManager.Instance.dialoguePanel.SetActive(false);
        }

        losePanel.SetActive(true);
        winPanel.SetActive(false);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("FailedSFX");
        }

        // Freeze player (do this after closing other panels since their close methods might unfreeze)
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null) player.SetFrozen(true);
    }

    public void RetryLevel()
    {
        // Unlock time just in case (though scene reload fixes it)
        Time.timeScale = 1f;

        // Reload current scene

        string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentScene);
    }

    public void GoToNextLevel()
    {
        Time.timeScale = 1f;

        // For now, return to the Map Selection or Map Hub

        Debug.Log("ResultUI: Returning to Map Selection...");
        UnityEngine.SceneManagement.SceneManager.LoadScene("SelectMap");

    }

    public void ExitLevel()
    {
        Time.timeScale = 1f;

        // Return to Map Selection

        Debug.Log("ResultUI: Exiting Level...");
        UnityEngine.SceneManagement.SceneManager.LoadScene("SelectMap");
    }
}
