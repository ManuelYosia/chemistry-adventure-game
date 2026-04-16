using System.Collections;
using UnityEngine;

public class LevelSessionManager : MonoBehaviour
{
    public static LevelSessionManager Instance;

    [Header("Level Context")]
    public int currentMapId = 1;
    public int currentLevelId = 1;
    public LevelData levelData;

    [System.Serializable]
    public class SaveResponse
    {
        public string status;
        public string message;
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.OnLevelCompleted += HandleLevelCompleted;

            // AUTOMATED LEVEL START

            if (levelData != null)
            {
                TaskManager.Instance.InitializeLevel(levelData);
            }
        }

        // Try to get map/level from TaskManager or Scene
        // You might want to set these values from a level loader or menu
    }

    private void OnDestroy()
    {
        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.OnLevelCompleted -= HandleLevelCompleted;
        }
    }

    private void HandleLevelCompleted()
    {
        StartCoroutine(ProcessLevelCompletion());
    }

    private IEnumerator ProcessLevelCompletion()
    {
        Debug.Log("LevelSessionManager: Starting completion process...");

        // 1. Stop timer and calculate final results
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.CalculateResult();
        }

        // 2. Wait a small beat for dramatic effect?
        yield return new WaitForSeconds(1f);

        // 3. Save to Backend
        if (Main.ApiManager != null)
        {
            int score = ScoreManager.Instance != null ? ScoreManager.Instance.FinalScore : 0;
            int stars = ScoreManager.Instance != null ? ScoreManager.Instance.Stars : 1;

            // We'll use values from TaskManager's LevelData if available

            int mapId = currentMapId;
            int levelId = currentLevelId;

            if (TaskManager.Instance.CurrentLevelData != null)
            {
                levelId = TaskManager.Instance.CurrentLevelData.levelId;
                // Maybe mapId is also part of LevelData? If not we use the currentMapId.
            }

            Debug.Log($"LevelSessionManager: Saving Result - Map:{mapId}, Level:{levelId}, Score:{score}, Stars:{stars}");


            yield return StartCoroutine(Main.ApiManager.SaveLevelResult<SaveResponse>(
                mapId,
                levelId,
                score,
                stars,

                true, // isCompleted
                false, // isFinalLevel (logic for this can be added later)
                (response) =>
                {
                    Debug.Log("LevelSessionManager: Result saved successfully! " + response.message);
                    if (ProgressManager.Instance != null)
                    {
                        ProgressManager.Instance.FetchProgress();
                    }
                }
            ));
        }

        // 4. Show Result UI
        if (ResultUI.Instance != null)
        {
            ResultUI.Instance.ShowWinPanel();
        }
    }
}
