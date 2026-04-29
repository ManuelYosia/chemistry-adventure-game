using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Library")]
    [SerializeField] private AudioLibrary audioLibrary;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    private bool isMuted = false;
    private const string MUTE_KEY = "AudioMuted";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadMuteState();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (AudioManager.Instance != null && !AudioManager.Instance.IsMuted())
        {
            AudioManager.Instance.PlayBGM("BGM");
        }
    }

    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }


    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }


    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetupButtonSounds();
    }

    private void Start()
    {
        // Initial setup for the first scene
        SetupButtonSounds();
    }


    /// <summary>
    /// Finds all buttons in the scene and adds a click sound listener.
    /// </summary>
    public void SetupButtonSounds()
    {
        Button[] buttons = Resources.FindObjectsOfTypeAll<Button>();
        foreach (Button button in buttons)
        {
            // Only handle buttons in the active scene (skip prefabs)
            if (button.gameObject.hideFlags == HideFlags.None && button.gameObject.scene.name != null)
            {
                // Add the global click sound if not already handled by a specific script
                if (button.GetComponent<PlaySoundOnClick>() == null)
                {
                    button.onClick.AddListener(() => PlaySFX("Click"));
                }

                // Automatically hook up ToggleMute if the button is tagged as "AudioButton"
                if (button.CompareTag("AudioButton"))
                {
                    button.onClick.AddListener(ToggleMute);
                }
            }
        }
    }


    private void LoadMuteState()
    {
        isMuted = PlayerPrefs.GetInt(MUTE_KEY, 0) == 1;
        UpdateAudioSources();
    }

    private void UpdateAudioSources()
    {
        if (bgmSource != null) bgmSource.mute = isMuted;
        if (sfxSource != null) sfxSource.mute = isMuted;
    }



    public void ToggleMute()
    {
        isMuted = !isMuted;
        PlayerPrefs.SetInt(MUTE_KEY, isMuted ? 1 : 0);
        PlayerPrefs.Save();
        UpdateAudioSources();
    }

    public bool IsMuted() => isMuted;

    /// <summary>
    /// Plays Background Music by ID from the Library.
    /// </summary>
    public void PlayBGM(string musicID)
    {
        if (audioLibrary == null) return;


        AudioData data = audioLibrary.GetAudio(musicID);
        if (data == null || data.clip == null) return;

        if (bgmSource.clip == data.clip && bgmSource.isPlaying) return;

        bgmSource.clip = data.clip;
        bgmSource.volume = data.volume;
        bgmSource.pitch = data.pitch;
        bgmSource.loop = true; // BGM usually loops
        bgmSource.mute = isMuted;
        bgmSource.Play();
    }

    /// <summary>
    /// Plays a Sound Effect by ID from the Library.
    /// </summary>
    public void PlaySFX(string soundID)
    {
        if (audioLibrary == null) return;

        AudioData data = audioLibrary.GetAudio(soundID);
        if (data == null || data.clip == null) return;

        // Note: sfxSource.mute is already updated via UpdateAudioSources()
        sfxSource.PlayOneShot(data.clip, data.volume);
    }

    // Deprecated methods for backward compatibility if needed
    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource == null || clip == null) return;
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.PlayOneShot(clip);
    }
}
