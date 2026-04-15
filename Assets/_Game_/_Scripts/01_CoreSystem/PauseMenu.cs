using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance;

    [Header("UI References")]
    [SerializeField] private GameObject pausePanel;

    private bool isPaused = false;
    public bool IsPaused => isPaused;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    private void Update()
    {
        
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        
        if (isPaused)
        {
            PauseGame();
        }
        else
        {
            ResumeGame();
        }
    }

    private void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);

        // Clear UI selection to prevent 'Enter' from re-triggering the button that opened the menu
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

        // Freeze player movement for safety (though TimeScale 0 handles most physics)
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null) player.SetFrozen(true);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);

        // Clear UI selection to prevent 'Enter' from re-triggering the Resume button
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

        // Unfreeze player
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null) player.SetFrozen(false);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentScene);
    }

    public void ExitLevel()
    {
        Time.timeScale = 1f;
        // In the project instructions, SelectMap is the hub
        UnityEngine.SceneManagement.SceneManager.LoadScene("SelectMap");
    }
}
