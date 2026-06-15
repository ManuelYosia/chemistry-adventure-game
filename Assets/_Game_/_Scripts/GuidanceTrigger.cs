using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// GuidanceTrigger.cs
/// Pasang script ini pada GameObject yang berisi tombol pembuka panduan
/// (misalnya tombol "?" di Home, SelectMap, atau SelectLevel screen).
///
/// Setup di Inspector:
/// - guidancePanel  : Drag referensi GuidancePanel GameObject ke sini
/// - openButton     : Tombol untuk membuka panel panduan
/// - targetTabIndex : Indeks tab tujuan (0: Ikatan Kimia, 1: Peta & Level, 2: Kontrol, 3: Skor)
/// </summary>
public class GuidanceTrigger : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GuidancePanel guidancePanel;
    [SerializeField] private Button openButton;

    [Header("Tab Configuration")]
    [Tooltip("Indeks tab yang akan langsung dibuka (0: Ikatan Kimia, 1: Peta & Level, 2: Kontrol, 3: Skor)")]
    [SerializeField] private int targetTabIndex = 0;

    [Header("Optional: Auto-find GuidancePanel di scene")]
    [Tooltip("Centang ini jika GuidancePanel tidak di-assign manual di Inspector")]
    [SerializeField] private bool autoFindPanel = false;

    private void Start()
    {
        if (autoFindPanel && guidancePanel == null)
            guidancePanel = FindFirstObjectByType<GuidancePanel>(FindObjectsInactive.Include);

        if (openButton != null)
            openButton.onClick.AddListener(OpenGuidance);
        else
            Debug.LogWarning("[GuidanceTrigger] openButton belum di-assign di Inspector.");
    }

    private void OnDestroy()
    {
        if (openButton != null)
            openButton.onClick.RemoveListener(OpenGuidance);
    }

    public void OpenGuidance()
    {
        if (guidancePanel != null)
            guidancePanel.OpenGuidance(targetTabIndex);
        else
            Debug.LogWarning("[GuidanceTrigger] GuidancePanel tidak ditemukan.");
    }

    /// <summary>
    /// Membuka tab tertentu secara dinamis melalui event / script lain.
    /// </summary>
    public void OpenGuidanceToTab(int tabIndex)
    {
        if (guidancePanel != null)
            guidancePanel.OpenGuidance(tabIndex);
        else
            Debug.LogWarning("[GuidanceTrigger] GuidancePanel tidak ditemukan.");
    }

    /// <summary>
    /// Bisa dipanggil langsung dari UnityEvent di Inspector tanpa perlu openButton.
    /// </summary>
    public void OpenGuidanceFromEvent() => OpenGuidance();
}
