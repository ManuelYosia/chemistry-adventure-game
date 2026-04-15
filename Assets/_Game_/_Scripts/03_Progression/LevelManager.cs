using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{

    [SerializeField]
    List<Button> levelCards;
    [SerializeField]
    List<LevelData> levels;


    [System.Serializable]
    public class LevelResult
    {
        public int map_id;
        public int level_id;
        public int score;
        public int stars;
    }

    [System.Serializable]
    public class GetMapResultsResponse
    {
        public string status;
        public string message;
        public LevelResult[] data;
    }

    [System.Serializable]
    public class ProgressData
    {
        public int progress_id;
        public int user_id;
        public int highest_unlocked_map_id;
        public int highest_unlocked_level_id;
        public int total_score;
        public int total_stars;
    }

    [System.Serializable]
    public class GetProgressResponse
    {
        public string status;
        public string message;
        public ProgressData data;
    }

    private void Start()
    {
        int currentMapId = PlayerPrefs.GetInt("CurrentMap", 1);
        
        // Initial state: Lock all levels
        for (int i = 0; i < levelCards.Count; i++)
        {
            levelCards[i].interactable = false;
            Transform lockedImage = levelCards[i].transform.Find("Image")?.Find("LockedImage");
            Transform progressText = levelCards[i].transform.Find("Description")?.transform.Find("ProgressText");
            Transform lockedText = levelCards[i].transform.Find("Description")?.transform.Find("LockedText");
            if (lockedImage != null) lockedImage.gameObject.SetActive(true);
            if (progressText != null) progressText.gameObject.SetActive(false);
            if (lockedText != null) lockedText.gameObject.SetActive(true);
        }

        StartCoroutine(Main.ApiManager.GetPlayerProgress<GetProgressResponse>(OnGetProgressSuccess));
        StartCoroutine(Main.ApiManager.GetMapLevelResults<GetMapResultsResponse>(currentMapId, OnGetLevelResultsSuccess));
    }

    private void OnGetProgressSuccess(GetProgressResponse response)
    {
        int currentMapId = PlayerPrefs.GetInt("CurrentMap", 1);
        int highestMapId = response.data.highest_unlocked_map_id;
        int highestLevelId = response.data.highest_unlocked_level_id;

        Debug.Log("Highest Level ID: " + highestLevelId);
        Debug.Log("Highest Map ID: " + highestMapId);
        Debug.Log("Current Map ID: " + currentMapId);

        for (int i = 0; i < levelCards.Count; i++)
        {
            int levelIndex = i + 1;
            bool isUnlocked = false;

            if (currentMapId < highestMapId)
            {
                isUnlocked = true;
            }
            else if (currentMapId == highestMapId)
            {
                if (levelIndex <= highestLevelId)
                {
                    isUnlocked = true;
                }
            }

            Debug.Log("Level " + (i+1) + " is unlocked: " + isUnlocked);

            levelCards[i].interactable = isUnlocked;
            Transform lockedImage = levelCards[i].transform.Find("Image")?.Find("LockedImage");
            Transform progressText = levelCards[i].transform.Find("Description")?.transform.Find("ProgressText");
            Transform lockedText = levelCards[i].transform.Find("Description")?.transform.Find("LockedText");
            if (lockedImage != null) lockedImage.gameObject.SetActive(!isUnlocked);
            if (progressText != null) progressText.gameObject.SetActive(isUnlocked);
            if (lockedText != null) lockedText.gameObject.SetActive(!isUnlocked);
        }
    }

    private void OnGetLevelResultsSuccess(GetMapResultsResponse response)
    {
        foreach (var result in response.data)
        {
            int index = result.level_id - 1;
            if (index >= 0 && index < levelCards.Count)
            {
                // Attempt to find and update star counter if it exists on the level card
                Transform starCounter = levelCards[index]
                .transform.Find("Description")?
                .transform.Find("ProgressText")?
                .transform.Find("StarContainer")?
                .transform.Find("StarCounter");

                if (starCounter != null)
                {
                    starCounter.GetComponent<Text>().text = $"{result.stars}/3";
                }
            }
        }
    }
}
