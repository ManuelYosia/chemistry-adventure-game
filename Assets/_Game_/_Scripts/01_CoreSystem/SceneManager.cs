using UnityEngine;

public class SceneManager : MonoBehaviour
{

    public void Play()
    {
        if (PlayerPrefs.HasKey("token"))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("SelectMap");
        }
       
    }

    public void NextScene(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);

    }
}
