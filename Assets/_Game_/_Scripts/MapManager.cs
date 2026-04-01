using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class MapManager : MonoBehaviour
{
    [SerializeField]
    List<MapData> maps;

    [SerializeField]
    List<Button> mapCards;

    [System.Serializable]
    public class ProgressData
    {
        public int progress_id;
        public int user_id;
        public int highest_unlocked_map;
        public int highest_unlocked_level;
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

    private void Update()
    {

        StartCoroutine(Main.ApiManager.GetPlayerProgress<GetProgressResponse>(OnGetProgressSuccess));

    }

    private void OnGetProgressSuccess(GetProgressResponse response)
    {
        
        for (int i = 0; i < response.data.highest_unlocked_map; i++)
        {
            Debug.Log("Unlocking map " + (i + 1));
            mapCards[i].interactable = true;
            mapCards[i].transform.Find("Image").transform.Find("LockedImage").gameObject.SetActive(false);
        }
    }
}
