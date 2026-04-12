using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ResultUI : MonoBehaviour
{
    public static ResultUI Instance;

    [Header("Panels")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;

    [Header("Win Panel Details")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI starsText;
    [SerializeField] private TextMeshProUGUI timeBonusText;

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

        // Freeze player
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null) player.SetFrozen(true);

        // Populate scores
        if (ScoreManager.Instance != null)
        {
            scoreText.text = "Score: " + ScoreManager.Instance.FinalScore;
            int stars = CalculateStars();
            starsText.text = "Stars: " + stars;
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
        losePanel.SetActive(true);
        winPanel.SetActive(false);

        // Freeze player
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null) player.SetFrozen(true);
    }

    private int CalculateStars()
    {
        // Placeholder logic for star calculation
        float time = TimerManager.Instance.RemainingTime;
        if (time > 120) return 3;
        if (time > 60) return 2;
        return 1;
    }

    public void RetryLevel()
    {
        // Reload current scene
        string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentScene);
    }

    public void GoToNextLevel()
    {
        // For now, return to the Map Selection or Map Hub
        // In a more advanced version, we could determine the next scene name string.
        Debug.Log("ResultUI: Returning to Map Selection...");
        UnityEngine.SceneManagement.SceneManager.LoadScene("SelectMap"); // Assuming this is the scene name from user's plan
    }
}
