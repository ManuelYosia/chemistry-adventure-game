using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class ApiManager : MonoBehaviour
{
    private string baseUrl = "http://chemistry-adventure-game-server.test/";

    private void Start()
    {
        StartCoroutine(GetUserData());

    }

    public IEnumerator Login()
    {
        yield return new WaitForSeconds(1f);
    }

    public IEnumerator Register()
    {
        yield return new WaitForSeconds(1f);
    }

    public IEnumerator GetUserData()
    {
        UnityWebRequest www = UnityWebRequest.Get(baseUrl);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(www.error);
        }
        else
        {
            // Show results as text
            Debug.Log(www.downloadHandler.text);
        }
    }
}
