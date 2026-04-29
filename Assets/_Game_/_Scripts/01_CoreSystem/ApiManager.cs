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
                try
                {
                    TResponse response = JsonUtility.FromJson<TResponse>(json);
                    onSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    Debug.LogError($"ApiManager: JSON Parse Error in Login - {e.Message}. Raw Response: {json}");
                }
            }
            else
            {
                // Try to parse error message from server even on 4xx/5xx errors
                string errorJson = www.downloadHandler.text;
                if (!string.IsNullOrEmpty(errorJson))
                {
                    try
                    {
                        TResponse errorRes = JsonUtility.FromJson<TResponse>(errorJson);
                        onSuccess?.Invoke(errorRes);
                    }
                    catch
                    {
                        Debug.LogError($"ApiManager: Failed to parse error JSON in Login. Raw: {errorJson}");
                        onSuccess?.Invoke(default);
                    }
                }
                else
                {
                    Debug.Log("Login error: " + www.error);
                    onSuccess?.Invoke(default);
                }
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
                try
                {
                    TResponse response = JsonUtility.FromJson<TResponse>(json);
                    onSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    Debug.LogError($"ApiManager: JSON Parse Error in Register - {e.Message}. Raw Response: {json}");
                }
            }
            else
            {
                // Try to parse error message from server even on 4xx/5xx errors
                string errorJson = www.downloadHandler.text;
                if (!string.IsNullOrEmpty(errorJson))
                {
                    try
                    {
                        TResponse errorRes = JsonUtility.FromJson<TResponse>(errorJson);
                        onSuccess?.Invoke(errorRes);
                    }
                    catch
                    {
                        Debug.LogError($"ApiManager: Failed to parse error JSON in Register. Raw: {errorJson}");
                        onSuccess?.Invoke(default);
                    }
                }
                else
                {
                    Debug.Log("Register error: " + www.error);
                    onSuccess?.Invoke(default);
                }
            }
        }
    }

    public IEnumerator Logout<TResponse>(Action<TResponse> onSuccess)
    {
        using (UnityWebRequest www = UnityWebRequest.Post(baseUrl + "logout", new WWWForm()))
        {
            www.SetRequestHeader("Authorization", "Bearer " + PlayerPrefs.GetString("token"));

            yield return www.SendWebRequest();
            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = www.downloadHandler.text;
                try
                {
                    TResponse response = JsonUtility.FromJson<TResponse>(json);
                    onSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    Debug.LogError($"ApiManager: JSON Parse Error in Logout - {e.Message}. Raw Response: {json}");
                }
            }
            else
            {
                Debug.Log("Logout error: " + www.error);
                onSuccess?.Invoke(default);
            }
        }
    }

    public IEnumerator GetUser<TResponse>(Action<TResponse> onSuccess)
    {

        UnityWebRequest www = UnityWebRequest.Get(baseUrl + "user");

        www.SetRequestHeader("Authorization", "Bearer " + PlayerPrefs.GetString("token"));
        www.SetRequestHeader("content-type", "application/json");

        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.Success)
        {
            string json = www.downloadHandler.text;
            try
            {
                TResponse response = JsonUtility.FromJson<TResponse>(json);
                onSuccess?.Invoke(response);
            }
            catch (Exception e)
            {
                Debug.LogError($"ApiManager: JSON Parse Error in GetUser - {e.Message}. Raw Response: {json}");
            }
        }
        else
        {
            Debug.Log(www.error);
        }


    }

    public IEnumerator GetPlayerProgress<TResponse>(Action<TResponse> onSuccess)
    {

        using (UnityWebRequest www = UnityWebRequest.Get(baseUrl + "progress"))
        {
            www.SetRequestHeader("Authorization", "Bearer " + PlayerPrefs.GetString("token"));
            www.SetRequestHeader("content-type", "application/json");

            yield return www.SendWebRequest();
            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = www.downloadHandler.text;
                try
                {
                    TResponse response = JsonUtility.FromJson<TResponse>(json);
                    onSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    Debug.LogError($"ApiManager: JSON Parse Error in GetPlayerProgress - {e.Message}. Raw Response: {json}");
                }
            }
            else
            {
                Debug.Log(www.error);
            }
        }

    }

    public IEnumerator GetPlayerMapData<TResponse>(Action<TResponse> onSuccess)
    {

        using (UnityWebRequest www = UnityWebRequest.Get(baseUrl + "level-result/map-stars"))
        {
            www.SetRequestHeader("Authorization", "Bearer " + PlayerPrefs.GetString("token"));
            www.SetRequestHeader("content-type", "application/json");

            yield return www.SendWebRequest();
            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = www.downloadHandler.text;
                try
                {
                    TResponse response = JsonUtility.FromJson<TResponse>(json);
                    onSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    Debug.LogError($"ApiManager: JSON Parse Error in GetPlayerMapData - {e.Message}. Raw Response: {json}");
                }
            }
            else
            {
                Debug.Log(www.error);
            }
        }
    }

    public IEnumerator SaveLevelResult<TResponse>(int mapId, int levelId, int score, int stars, bool isCompleted, bool isFinalLevel, Action<TResponse> onSuccess)
    {
        WWWForm form = new WWWForm();
        form.AddField("map_id", mapId);
        form.AddField("level_id", levelId);
        form.AddField("score", score);
        form.AddField("stars", stars);
        form.AddField("is_completed", isCompleted ? 1 : 0);
        form.AddField("is_final_level", isFinalLevel ? 1 : 0);

        using (UnityWebRequest www = UnityWebRequest.Post(baseUrl + "level-result/save", form))
        {
            www.SetRequestHeader("Authorization", "Bearer " + PlayerPrefs.GetString("token"));

            yield return www.SendWebRequest();
            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = www.downloadHandler.text;
                try
                {
                    TResponse response = JsonUtility.FromJson<TResponse>(json);
                    onSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    Debug.LogError($"ApiManager: JSON Parse Error in SaveLevelResult - {e.Message}. Raw Response: {json}");
                }
            }
            else
            {
                Debug.Log(www.error);
            }
        }
    }

    public IEnumerator GetMapLevelResults<TResponse>(int mapId, Action<TResponse> onSuccess)
    {
        string url = $"{baseUrl}level-result/map?map_id={mapId}";
        using (UnityWebRequest www = UnityWebRequest.Get(url))
        {
            www.SetRequestHeader("Authorization", "Bearer " + PlayerPrefs.GetString("token"));

            yield return www.SendWebRequest();
            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = www.downloadHandler.text;
                try
                {
                    TResponse response = JsonUtility.FromJson<TResponse>(json);
                    onSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    Debug.LogError($"ApiManager: JSON Parse Error in GetMapLevelResults - {e.Message}. Raw Response: {json}");
                }
            }
            else
            {
                Debug.Log(www.error);
            }
        }
    }

    public IEnumerator GetGlobalLeaderboard<TResponse>(int limit, Action<TResponse> onSuccess)
    {
        string url = $"{baseUrl}leaderboard/global?limit={limit}";
        using (UnityWebRequest www = UnityWebRequest.Get(url))
        {
            // Optional: Leaderboard might be public, but adding auth header just in case based on pattern
            www.SetRequestHeader("Authorization", "Bearer " + PlayerPrefs.GetString("token"));

            yield return www.SendWebRequest();
            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = www.downloadHandler.text;
                try
                {
                    TResponse response = JsonUtility.FromJson<TResponse>(json);
                    onSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    Debug.LogError($"ApiManager: JSON Parse Error in GetGlobalLeaderboard - {e.Message}. Raw Response: {json}");
                }
            }
            else
            {
                Debug.Log(www.error);
            }
        }
    }
}
