using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{

    [SerializeField]
    List<Button> levelCards;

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

        for (int i = 0; i < response.data.highest_unlocked_level; i++)
        {
            Debug.Log("Unlocking Level " + (i + 1));
            levelCards[i].interactable = true;
            levelCards[i].transform.Find("Image").transform.Find("LockedImage").gameObject.SetActive(false);
        }
    }
}
