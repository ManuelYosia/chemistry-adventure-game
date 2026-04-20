using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class AudioToggleUI : MonoBehaviour
{
    [SerializeField] private Sprite unmutedSprite;
    [SerializeField] private Sprite mutedSprite;
    [SerializeField] private Image buttonImage;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnToggleClicked);
    }

    private void Start()
    {
        UpdateIcon();
    }

    private void OnToggleClicked()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ToggleMute();
            UpdateIcon();
        }
    }

    private void UpdateIcon()
    {
        if (AudioManager.Instance == null || buttonImage == null) return;

        buttonImage.sprite = AudioManager.Instance.IsMuted() ? mutedSprite : unmutedSprite;
    }
}
