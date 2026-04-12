using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System;

public class MapManager : MonoBehaviour
{
    [SerializeField]
    List<MapData> maps;

    [SerializeField]
    List<Button> mapCards;

    int highestUnlockedMap;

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

    [System.Serializable]
    public class PlayerMapData
    {
        public int map_id;
        public int total_stars;
    }

    [System.Serializable]
    public class GetPlayerMapDataResponse
    {
        public string status;
        public string message;
        public PlayerMapData[] data;
    }

    private void Start()
    {
        // Setup initial state and listeners
        for (int i = 0; i < mapCards.Count; i++)
        {
            mapCards[i].interactable = false;
            Transform lockedImage = mapCards[i].transform.Find("Image")?.Find("LockedImage");
            Transform lockedText = mapCards[i].transform.Find("Description")?.transform.Find("LockedText");
            Transform progressText = mapCards[i].transform.Find("Description")?.transform.Find("ProgressText");
            if (lockedImage != null) lockedImage.gameObject.SetActive(true);
            if (lockedText != null) lockedText.gameObject.SetActive(true);
            if (progressText != null) progressText.gameObject.SetActive(false);

            // Add click listener
            int index = i;
            mapCards[i].onClick.AddListener(() => OnMapCardClicked(index));
        }

        // Fetch player progress once when the map screen is opened
        StartCoroutine(Main.ApiManager.GetPlayerProgress<GetProgressResponse>(OnGetProgressSuccess));
        StartCoroutine(Main.ApiManager.GetPlayerMapData<GetPlayerMapDataResponse>(OnGetPlayerMapSuccess));
    }

    private void OnMapCardClicked(int index)
    {
        if (index < maps.Count && maps[index] != null)
        {
            // Update CurrentMap PlayerPrefs
            PlayerPrefs.SetInt("CurrentMap", maps[index].mapId);
            PlayerPrefs.Save();

            Debug.Log($"Map {maps[index].mapId} ({maps[index].mapName}) selected. Transitioning to: {maps[index].sceneName}");

            // Trigger Scene Transition
            SceneManager sceneManager = FindFirstObjectByType<SceneManager>();
            if (sceneManager != null)
            {
                sceneManager.NextScene(maps[index].sceneName);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(maps[index].sceneName);
            }
        }
    }


    private void OnGetProgressSuccess(GetProgressResponse response)
    {
        highestUnlockedMap = response.data.highest_unlocked_map_id;

        // Unlock maps based on highest_unlocked_map_id (1-indexed from backend)
        for (int i = 0; i < highestUnlockedMap; i++)
        {
            mapCards[i].interactable = true;
            Transform lockedImage = mapCards[i].transform.Find("Image")?.Find("LockedImage");
            Transform lockedText = mapCards[i].transform.Find("Description")?.transform.Find("LockedText");
            Transform progressText = mapCards[i].transform.Find("Description")?.transform.Find("ProgressText");
            if (lockedImage != null) lockedImage.gameObject.SetActive(false);
            if (lockedText != null) lockedText.gameObject.SetActive(false);
            if (progressText != null) progressText.gameObject.SetActive(true);
        }
    }

    private void OnGetPlayerMapSuccess(GetPlayerMapDataResponse response)
    {
        foreach (PlayerMapData pMap in response.data)
        {
            // Find the matching map index
            int index = maps.FindIndex(m => m.mapId == pMap.map_id);
            if (index == -1 || index >= mapCards.Count) continue;

            Transform starCounter = mapCards[index]
                .transform.Find("Description")?
                .transform.Find("ProgressText")?
                .transform.Find("StarContainer")?
                .transform.Find("StarCounter");


            if (starCounter != null)
            {
                starCounter.GetComponent<Text>().text = $"{pMap.total_stars}/15";
            }
        }
    }
}
