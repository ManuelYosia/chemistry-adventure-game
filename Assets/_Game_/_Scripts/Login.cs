using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static UnityEngine.Audio.ProcessorInstance;

public class Login : MonoBehaviour
{
    [SerializeField]   
    InputField emailField;

    [SerializeField]
    InputField passwordField;

    [SerializeField]
    GameObject authContainer;

    [SerializeField]
    GameObject profileContainer;

    [SerializeField]
    GameObject panel;

    [System.Serializable]
    public class User
    {
        public int id;
        public string username;
        public string email;
    }
    
    [System.Serializable]
    public class LoginData
    {
        public string token;
        public User user;
    }
    [System.Serializable]
    public class LoginResponse
    {
        public string status;
        public string message;
        public LoginData data;
    }

    public void OnSubmit()
    {
        StartCoroutine(Main.ApiManager.Login<LoginResponse>(emailField.text, passwordField.text, OnLoginSuccess));
    }

    void OnLoginSuccess(LoginResponse response)
    {
        emailField.text = "";
        passwordField.text = "";

        PlayerPrefs.SetString("token", response.data.token);
        PlayerPrefs.SetString("username", response.data.user.username);
        PlayerPrefs.SetString("email", response.data.user.email);

        Debug.Log("Login successful! Token: " + response.data.token);
        Debug.Log("message: " + response.message);

        PlayerPrefs.Save();

        panel.SetActive(false);
        authContainer.SetActive(false);
        profileContainer.SetActive(true);
    }
    
}
