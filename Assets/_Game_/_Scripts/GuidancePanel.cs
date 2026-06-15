using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// GuidancePanel.cs
/// Main controller untuk panel panduan pemain Chemistry Adventure.
/// Pasang script ini pada GameObject "GuidancePanel" di dalam Canvas.
///
/// Setup di Inspector:
/// - panelCanvasGroup   : CanvasGroup pada GuidancePanel
/// - closeButton        : Tombol X untuk menutup panel
/// - contentScrollRect  : ScrollRect pada ContentArea
/// - tabButtons         : List 4 Button tab (urutan: Ikatan Kimia, Peta & Level, Kontrol, Skor)
/// - tabContents        : List 4 GameObject konten tab (urutan sama dengan tabButtons)
/// </summary>
public class GuidancePanel : MonoBehaviour
{
    [Header("Panel References")]
    [SerializeField] private CanvasGroup panelCanvasGroup;
    [SerializeField] private Button closeButton;
    [SerializeField] private ScrollRect contentScrollRect;

    [Header("Tab System")]
    [SerializeField] private List<Button> tabButtons = new();
    [SerializeField] private List<GameObject> tabContents = new();

    [Header("Tab Active Style")]
    [SerializeField] private Color tabActiveBackground = new(1f, 1f, 1f, 1f);
    [SerializeField] private Color tabActiveText = new(0.89f, 0.79f, 0.31f, 1f);   // #e2c94e
    [SerializeField] private Color tabInactiveBackground = new(0.93f, 0.93f, 0.93f, 1f);
    [SerializeField] private Color tabInactiveText = new(0.4f, 0.4f, 0.4f, 1f);

    [Header("Animation")]
    [SerializeField] private float fadeDuration = 0.2f;

    [Header("Audio SFX Names")]
    [SerializeField] private string openSfxName = "Click";
    [SerializeField] private string closeSfxName = "Click";
    [SerializeField] private string tabSwitchSfxName = "Click";

    private int currentTabIndex = -1;
    private Coroutine fadeCoroutine;

    // ─────────────────────────────────────────────
    // Unity Lifecycle
    // ─────────────────────────────────────────────

    private void OnEnable()
    {
        RegisterListeners();

        // Matikan semua konten tab untuk memastikan kondisi awal bersih

        for (int i = 0; i < tabContents.Count; i++)
        {
            if (tabContents[i] != null)
                tabContents[i].SetActive(false);
        }

        // Buka tab default (0) jika indeks tidak valid, jika tidak gunakan indeks saat ini
        if (currentTabIndex < 0 || currentTabIndex >= tabContents.Count)
        {
            currentTabIndex = -1; // Reset agar SelectTab dipaksa berjalan
            SelectTab(0);
        }
        else
        {
            int target = currentTabIndex;
            currentTabIndex = -1; // Reset agar SelectTab dipaksa berjalan
            SelectTab(target);
        }
    }

    private void OnDisable()
    {
        UnregisterListeners();
    }

    private void Update()
    {
        // Tekan Escape untuk menutup panel
        if (Input.GetKeyDown(KeyCode.Escape))
            ClosePanel();
    }

    // ─────────────────────────────────────────────
    // Listeners
    // ─────────────────────────────────────────────

    private void RegisterListeners()
    {
        if (closeButton != null)
            closeButton.onClick.AddListener(ClosePanel);

        for (int i = 0; i < tabButtons.Count; i++)
        {
            int index = i; // Capture untuk closure
            tabButtons[i].onClick.AddListener(() => SelectTab(index));
        }
    }

    private void UnregisterListeners()
    {
        if (closeButton != null)
            closeButton.onClick.RemoveListener(ClosePanel);

        foreach (var btn in tabButtons)
            btn.onClick.RemoveAllListeners();
    }

    // ─────────────────────────────────────────────
    // Tab Logic
    // ─────────────────────────────────────────────

    public void SelectTab(int tabIndex)
    {
        if (tabIndex < 0 || tabIndex >= tabContents.Count) return;

        // Deteksi apakah ini pemanggilan pertama kali saat panel diaktifkan

        bool isInitialSelection = currentTabIndex == -1;
        if (tabIndex == currentTabIndex) return;

        // Sembunyikan konten tab sebelumnya
        if (currentTabIndex >= 0 && currentTabIndex < tabContents.Count)
            if (tabContents[currentTabIndex] != null)
                tabContents[currentTabIndex].SetActive(false);

        // Tampilkan konten tab baru
        currentTabIndex = tabIndex;
        if (tabContents[tabIndex] != null)
            tabContents[tabIndex].SetActive(true);

        // Reset scroll ke atas
        if (contentScrollRect != null)
            contentScrollRect.verticalNormalizedPosition = 1f;

        RefreshTabStyles();

        // Mainkan SFX hanya jika berpindah tab karena interaksi pengguna (bukan inisialisasi)
        if (!isInitialSelection)
        {
            PlaySfx(tabSwitchSfxName);
        }
    }

    private void RefreshTabStyles()
    {
        for (int i = 0; i < tabButtons.Count; i++)
        {
            if (tabButtons[i] == null) continue;

            Image btnImage = tabButtons[i].GetComponent<Image>();
            TextMeshProUGUI btnText = tabButtons[i].GetComponentInChildren<TextMeshProUGUI>();

            bool isActive = i == currentTabIndex;

            if (btnImage != null)
                btnImage.color = isActive ? tabActiveBackground : tabInactiveBackground;

            if (btnText != null)
                btnText.color = isActive ? tabActiveText : tabInactiveText;
        }
    }

    // ─────────────────────────────────────────────
    // Open / Close
    // ─────────────────────────────────────────────

    public void OpenPanel()
    {
        OpenGuidance(0);
    }

    /// <summary>
    /// Membuka panel panduan langsung pada tab tertentu.
    /// </summary>
    /// <param name="targetTabIndex">Indeks tab tujuan (0: Ikatan Kimia, 1: Peta, 2: Kontrol, 3: Skor)</param>
    public void OpenGuidance(int targetTabIndex)
    {
        if (targetTabIndex >= 0 && targetTabIndex < tabContents.Count)
        {
            if (gameObject.activeSelf)
            {
                SelectTab(targetTabIndex);
            }
            else
            {
                currentTabIndex = targetTabIndex;
                gameObject.SetActive(true);
                SelectTab(targetTabIndex);
            }
        }
        else
        {
            gameObject.SetActive(true);
        }

        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(Fade(0f, 1f, fadeDuration));

        PlaySfx(openSfxName);
    }

    public void ClosePanel()
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(Fade(1f, 0f, fadeDuration, () => gameObject.SetActive(false)));

        PlaySfx(closeSfxName);
    }

    private IEnumerator Fade(float from, float to, float duration, System.Action onComplete = null)
    {
        if (panelCanvasGroup == null)
        {
            gameObject.SetActive(to > 0.5f);
            onComplete?.Invoke();
            yield break;
        }

        panelCanvasGroup.alpha = from;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            panelCanvasGroup.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }

        panelCanvasGroup.alpha = to;
        onComplete?.Invoke();
    }

    private void PlaySfx(string sfxName)
    {
        if (!string.IsNullOrEmpty(sfxName) && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(sfxName);
        }
    }
}
