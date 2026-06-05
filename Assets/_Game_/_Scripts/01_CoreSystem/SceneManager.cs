using UnityEngine;

public class SceneManager : MonoBehaviour
{

    public void Play()
    {
        if (PlayerPrefs.HasKey("token"))
        {
            if (PlayerPrefs.GetInt("CurrentMap") == 1 && PlayerPrefs.GetInt("HighestMapId") == 1)
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("Prolog_Scene");
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("SelectMap");
            }
            
        }

    }

    public void NextScene(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);

    }
}
