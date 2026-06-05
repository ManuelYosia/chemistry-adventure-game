using System;
using System.Collections;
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

    [Serializable]
    public class LogoutResponse
    {
        public string status;
        public string message;
    }

    private void OnEnable()
    {
        if (PlayerPrefs.HasKey("token"))
        {
            StartCoroutine(Main.ApiManager.GetUser<GetUserResponse>(OnGetUserSuccess));
        }
    }

    private void OnGetUserSuccess(GetUserResponse response)
    {
        usernameObject.text = response.data.username;
        levelObject.text = "Level " + response.data.highest_unlocked_map + "-" + response.data.highest_unlocked_level;

        PlayerPrefs.SetInt("HighestMapId", response.data.highest_unlocked_map);
        PlayerPrefs.SetInt("HighestLevelId", response.data.highest_unlocked_level);
        PlayerPrefs.Save();
    }
    public void Logout()
    {
        StartCoroutine(Main.ApiManager.Logout<LogoutResponse>(OnLogoutResponse));
    }

    private void OnLogoutResponse(LogoutResponse response)
    {
        PlayerPrefs.DeleteKey("token");
        PlayerPrefs.DeleteKey("username");
        PlayerPrefs.DeleteKey("email");
        PlayerPrefs.Save();

        // Load the initial scene (assuming Intro or Login scene)
        // Since we are using UnityEngine.SceneManagement.SceneManager, we specify it clearly
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
