using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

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
