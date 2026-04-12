using UnityEngine;
using System.Collections;

public class ProgressManager : MonoBehaviour
{
    public static ProgressManager Instance;

    public int HighestUnlockedMapId { get; private set; } = 1;
    public int HighestUnlockedLevelId { get; private set; } = 1;

    [System.Serializable]
    public class ProgressResponse
    {
        public string status;
        public string message;
        public ProgressData data;
    }

    [System.Serializable]
    public class ProgressData
    {
        public int highest_unlocked_map_id;
        public int highest_unlocked_level_id;
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
        // Optionally persist across scenes if needed
        // DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        FetchProgress();
    }

    public void FetchProgress()
    {
        if (Main.ApiManager != null)
        {
            StartCoroutine(Main.ApiManager.GetPlayerProgress<ProgressResponse>(OnFetchSuccess));
        }
    }

    private void OnFetchSuccess(ProgressResponse response)
    {
        if (response.status == "success")
        {
            HighestUnlockedMapId = response.data.highest_unlocked_map_id;
            HighestUnlockedLevelId = response.data.highest_unlocked_level_id;
            Debug.Log($"ProgressManager: Progress updated - Map:{HighestUnlockedMapId}, Level:{HighestUnlockedLevelId}");
        }
    }

    public void UpdateLocalProgress(int mapId, int levelId)
    {
        // Simple logic: if we finished a level, the NEXT one is potentially unlocked
        // The backend handles the actual calculation, so we usually just FetchProgress after a save.
        FetchProgress();
    }
}
