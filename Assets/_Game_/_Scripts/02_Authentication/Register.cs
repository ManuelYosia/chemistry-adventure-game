using UnityEngine;
using UnityEngine.UI;

public class Register : MonoBehaviour
{
    [SerializeField]
    InputField emailField;

    [SerializeField]
    InputField usernameField;

    [SerializeField]
    InputField passwordField;

    [SerializeField]
    GameObject panel;

    [System.Serializable]
    public class RegisterResponse
    {
        public string status;
        public string message;
    }


    public void OnSubmit()
    {
        StartCoroutine(Main.ApiManager.Register<RegisterResponse>(usernameField.text, emailField.text, passwordField.text, OnRegisterSuccess));
    }

    void OnRegisterSuccess(RegisterResponse response)
    {
        emailField.text = "";
        passwordField.text = "";
        usernameField.text = "";
        Debug.Log("Registration successful! Message: " + response.message);

        panel.SetActive(false);
    }
}
