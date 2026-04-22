using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Login : MonoBehaviour
{
    [SerializeField]
    InputField emailField;

    [SerializeField]
    InputField passwordField;

    [SerializeField]
    TextMeshProUGUI errorText;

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

    private void Start()
    {
        if (errorText != null) errorText.text = "";
    }

    public void OnSubmit()
    {
        // Client-side validation
        if (string.IsNullOrEmpty(emailField.text) || string.IsNullOrEmpty(passwordField.text))
        {
            if (errorText != null) errorText.text = "Tolong isi semua data!";
            return;
        }

        if (errorText != null) errorText.text = "Logging in...";
        StartCoroutine(Main.ApiManager.Login<LoginResponse>(emailField.text, passwordField.text, OnLoginResponse));
    }

    void OnLoginResponse(LoginResponse response)
    {
        if (response == null || response.status == "error")
        {
            if (errorText != null) errorText.text = response != null ? response.message : "Network Error";
            return;
        }

        errorText.text = "";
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
