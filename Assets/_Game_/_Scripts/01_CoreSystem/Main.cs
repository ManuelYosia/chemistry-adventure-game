using UnityEngine;

public class Main : MonoBehaviour
{
    public static Main Instance;
    public static ApiManager ApiManager;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        ApiManager = GetComponent<ApiManager>();
    }

    void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBGM("BGM");
        }
    }

}
