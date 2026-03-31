using System;
using UnityEngine;
using UnityEngine.UI;

public class Account : MonoBehaviour
{
    [SerializeField]
    Text usernameObject;

    [SerializeField]
    Text levelObject;

    [System.Serializable]
    public class User
    {
        public string username;
        public string email;
        public int highest_unlocked_map;
        public int highest_unlocked_level;
        public int total_score;
        public int total_stars;
    }

    public class GetUserResponse
    {
        public string status;
        public string message;
        public User data;
    }

    private void Start()
    {
        if(PlayerPrefs.HasKey("token"))
        {
            StartCoroutine(Main.ApiManager.GetUser<GetUserResponse>(OnGetUserSuccess));
        }
    }

    private void Update()
    {
        if(PlayerPrefs.HasKey("token"))
        {
            StartCoroutine(Main.ApiManager.GetUser<GetUserResponse>(OnGetUserSuccess));
        }

    }

    private void OnGetUserSuccess(GetUserResponse response)
    {
        usernameObject.text = response.data.username;
        levelObject.text = "Level " + response.data.highest_unlocked_map + "-" + response.data.highest_unlocked_level;
    }
}
