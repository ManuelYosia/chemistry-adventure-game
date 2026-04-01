using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using static UnityEngine.Audio.ProcessorInstance;

public class ApiManager : MonoBehaviour
{
    private string baseUrl = "http://chemistry-adventure-game-server.test/";

    public IEnumerator Login<TResponse>(string email, string password, Action<TResponse> onSuccess)
    {
        WWWForm form = new WWWForm();

        form.AddField("email", email);
        form.AddField("password", password);

        using (UnityWebRequest www = UnityWebRequest.Post(baseUrl + "login", form))
        {
            yield return www.SendWebRequest();
            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = www.downloadHandler.text;
                TResponse response = JsonUtility.FromJson<TResponse>(json);


                onSuccess?.Invoke(response);
            }
            else
            {
                Debug.Log(www.error);
            }
        }
    }

    public IEnumerator Register<TResponse>(string username, string email, string password, Action<TResponse> onSuccess)
    {
        WWWForm form = new WWWForm();

        form.AddField("username", username);
        form.AddField("email", email);
        form.AddField("password", password);

        using (UnityWebRequest www = UnityWebRequest.Post(baseUrl + "register", form))
        {
            yield return www.SendWebRequest();
            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = www.downloadHandler.text;
                TResponse response = JsonUtility.FromJson<TResponse>(json);


                onSuccess?.Invoke(response);
            }
            else
            {
                Debug.Log(www.error);
            }
        }
    }

    public IEnumerator GetUser<TResponse>(Action<TResponse> onSuccess)
    {

        using (UnityWebRequest www = UnityWebRequest.Get(baseUrl + "user"))
        {
            www.SetRequestHeader("Authorization", "Bearer " + PlayerPrefs.GetString("token"));
            www.SetRequestHeader("content-type", "application/json");

            yield return www.SendWebRequest();
            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = www.downloadHandler.text;
                TResponse response = JsonUtility.FromJson<TResponse>(json);

                onSuccess?.Invoke(response);
            }
            else
            {
                Debug.Log(www.error);
            }
        }

    }

    public IEnumerator GetPlayerProgress<TResponse>(Action<TResponse> onSuccess)
    {

        using (UnityWebRequest www = UnityWebRequest.Get(baseUrl + "user"))
        {
            www.SetRequestHeader("Authorization", "Bearer " + PlayerPrefs.GetString("token"));
            www.SetRequestHeader("content-type", "application/json");

            yield return www.SendWebRequest();
            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = www.downloadHandler.text;
                TResponse response = JsonUtility.FromJson<TResponse>(json);

                onSuccess?.Invoke(response);
            }
            else
            {
                Debug.Log(www.error);
            }
        }

    }
}
