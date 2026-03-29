using UnityEngine;

public class Main : MonoBehaviour
{
    public static Main Instance;
    private ApiManager ApiManager;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        ApiManager = GetComponent<ApiManager>();
    }


}
