using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Register : MonoBehaviour
{
    [SerializeField]
    InputField emailField;

    [SerializeField]
    InputField usernameField;

    [SerializeField]
    InputField passwordField;

    [SerializeField]
    TextMeshProUGUI errorText;

    [SerializeField]
    GameObject panel;

    [System.Serializable]
    public class RegisterResponse
    {
        public string status;
        public string message;
    }

    private void Start()
    {
        if (errorText != null) errorText.text = "";
    }

    public void OnSubmit()
    {
        // Client-side validation
        if (string.IsNullOrEmpty(usernameField.text) || string.IsNullOrEmpty(emailField.text) || string.IsNullOrEmpty(passwordField.text))
        {
            if (errorText != null) errorText.text = "Please fill all fields!";
            return;
        }

        if (errorText != null) errorText.text = "Registering...";
        StartCoroutine(Main.ApiManager.Register<RegisterResponse>(usernameField.text, emailField.text, passwordField.text, OnRegisterResponse));
    }

    void OnRegisterResponse(RegisterResponse response)
    {
        if (response == null || response.status == "error")
        {
            if (errorText != null) errorText.text = response != null ? response.message : "Registration Failed";
            return;
        }

        errorText.text = "Success! Please Login.";
        emailField.text = "";
        passwordField.text = "";
        usernameField.text = "";
        Debug.Log("Registration successful! Message: " + response.message);

        Invoke(nameof(ClosePanel), 1.5f);
    }

    void ClosePanel()
    {
        panel.SetActive(false);
    }
}
