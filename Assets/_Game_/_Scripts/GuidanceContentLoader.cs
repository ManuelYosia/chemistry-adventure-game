using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// GuidanceContentLoader.cs
/// Mengisi semua TextMeshProUGUI dan Image di panel panduan menggunakan data dari GuidanceContentData.
/// Pasang script ini pada GameObject ContentArea atau GuidancePanel.
///
/// Setup di Inspector:
/// - contentData    : Drag ScriptableObject GuidanceContentData ke sini
/// - Semua field TMP dan Image di bawah perlu di-assign ke masing-masing objek di hierarchy
/// </summary>
public class GuidanceContentLoader : MonoBehaviour
{
    [Header("Content Data")]
    [SerializeField] private GuidanceContentData contentData;

    [Header("─── TAB 1: Ikatan Kimia ───")]
    [SerializeField] private TextMeshProUGUI txtIkatanKimiaIntro;
    [SerializeField] private Image imgIkatanKimiaIntro;
    [SerializeField] private TextMeshProUGUI txtIkatanIonDesc;
    [SerializeField] private Image imgIkatanIon;
    [SerializeField] private TextMeshProUGUI txtIkatanKovalenDesc;
    [SerializeField] private Image imgIkatanKovalen;
    [SerializeField] private TextMeshProUGUI txtIkatanLogamDesc;
    [SerializeField] private Image imgIkatanLogam;
    [SerializeField] private TextMeshProUGUI txtIkatanTunggalDesc;
    [SerializeField] private Image imgIkatanTunggal;
    [SerializeField] private TextMeshProUGUI txtIkatanRangkap2Desc;
    [SerializeField] private Image imgIkatanRangkap2;
    [SerializeField] private TextMeshProUGUI txtIkatanRangkap3Desc;
    [SerializeField] private Image imgIkatanRangkap3;
    [SerializeField] private TextMeshProUGUI txtIkatanTip;
    [SerializeField] private Image imgIkatanTip;

    [Header("─── TAB 2: Peta & Level ───")]
    [SerializeField] private TextMeshProUGUI txtPetaIntro;
    [SerializeField] private Image imgPetaIntro;
    [SerializeField] private TextMeshProUGUI txtZonaSekolah;
    [SerializeField] private Image imgZonaSekolah;
    [SerializeField] private TextMeshProUGUI txtZonaKota;
    [SerializeField] private Image imgZonaKota;
    [SerializeField] private TextMeshProUGUI txtZonaHutan;
    [SerializeField] private Image imgZonaHutan;
    [SerializeField] private TextMeshProUGUI txtStep1;
    [SerializeField] private Image imgStep1;
    [SerializeField] private TextMeshProUGUI txtStep2;
    [SerializeField] private Image imgStep2;
    [SerializeField] private TextMeshProUGUI txtStep3;
    [SerializeField] private Image imgStep3;
    [SerializeField] private TextMeshProUGUI txtStep4;
    [SerializeField] private Image imgStep4;
    [SerializeField] private TextMeshProUGUI txtStep5;
    [SerializeField] private Image imgStep5;

    [Header("─── TAB 3: Kontrol ───")]
    [SerializeField] private TextMeshProUGUI txtKontrolWASD;
    [SerializeField] private Image imgKontrolWASD;
    [SerializeField] private TextMeshProUGUI txtKontrolE;
    [SerializeField] private Image imgKontrolE;
    [SerializeField] private TextMeshProUGUI txtKontrolEsc;
    [SerializeField] private Image imgKontrolEsc;
    [SerializeField] private TextMeshProUGUI txtCombinerKlikKiri;
    [SerializeField] private Image imgCombinerKlikKiri;
    [SerializeField] private TextMeshProUGUI txtCombinerKlikKanan;
    [SerializeField] private Image imgCombinerKlikKanan;
    [SerializeField] private TextMeshProUGUI txtCombinerKlikGaris;
    [SerializeField] private Image imgCombinerKlikGaris;
    [SerializeField] private TextMeshProUGUI txtCombinerTip;
    [SerializeField] private Image imgCombinerTip;

    [Header("─── TAB 4: Skor ───")]
    [SerializeField] private TextMeshProUGUI txtSkorBintang3;
    [SerializeField] private Image imgSkorBintang3;
    [SerializeField] private TextMeshProUGUI txtSkorBintang2;
    [SerializeField] private Image imgSkorBintang2;
    [SerializeField] private TextMeshProUGUI txtSkorBintang1;
    [SerializeField] private Image imgSkorBintang1;
    [SerializeField] private TextMeshProUGUI txtLeaderboardGlobal;
    [SerializeField] private Image imgLeaderboardGlobal;
    [SerializeField] private TextMeshProUGUI txtLeaderboardLevel;
    [SerializeField] private Image imgLeaderboardLevel;

    // ─────────────────────────────────────────────
    // Unity Lifecycle
    // ─────────────────────────────────────────────

    private void Awake()
    {
        if (contentData == null)
        {
            Debug.LogError("[GuidanceContentLoader] contentData belum di-assign di Inspector!");
            return;
        }

        LoadAllContent();
    }

    // ─────────────────────────────────────────────
    // Loader
    // ─────────────────────────────────────────────

    private void LoadAllContent()
    {
        // TAB 1: Ikatan Kimia
        var kimia = contentData.tabIkatanKimia;
        if (kimia != null)
        {
            SetText(txtIkatanKimiaIntro, kimia.ikatanKimiaIntro);
            SetImage(imgIkatanKimiaIntro, kimia.ikatanKimiaIntroSprite);

            SetText(txtIkatanIonDesc, kimia.ikatanIonDesc);
            SetImage(imgIkatanIon, kimia.ikatanIonSprite);

            SetText(txtIkatanKovalenDesc, kimia.ikatanKovalenDesc);
            SetImage(imgIkatanKovalen, kimia.ikatanKovalenSprite);

            SetText(txtIkatanLogamDesc, kimia.ikatanLogamDesc);
            SetImage(imgIkatanLogam, kimia.ikatanLogamSprite);

            SetText(txtIkatanTunggalDesc, kimia.ikatanTunggalDesc);
            SetImage(imgIkatanTunggal, kimia.ikatanTunggalSprite);

            SetText(txtIkatanRangkap2Desc, kimia.ikatanRangkap2Desc);
            SetImage(imgIkatanRangkap2, kimia.ikatanRangkap2Sprite);

            SetText(txtIkatanRangkap3Desc, kimia.ikatanRangkap3Desc);
            SetImage(imgIkatanRangkap3, kimia.ikatanRangkap3Sprite);

            SetText(txtIkatanTip, kimia.ikatanTip);
            SetImage(imgIkatanTip, kimia.ikatanTipSprite);
        }

        // TAB 2: Peta & Level
        var peta = contentData.tabPetaLevel;
        if (peta != null)
        {
            SetText(txtPetaIntro, peta.petaIntro);
            SetImage(imgPetaIntro, peta.petaIntroSprite);

            SetText(txtZonaSekolah, peta.zonaSekolahDesc);
            SetImage(imgZonaSekolah, peta.zonaSekolahSprite);

            SetText(txtZonaKota, peta.zonaKotaDesc);
            SetImage(imgZonaKota, peta.zonaKotaSprite);

            SetText(txtZonaHutan, peta.zonaHutanDesc);
            SetImage(imgZonaHutan, peta.zonaHutanSprite);

            SetText(txtStep1, peta.step1Desc);
            SetImage(imgStep1, peta.step1Sprite);

            SetText(txtStep2, peta.step2Desc);
            SetImage(imgStep2, peta.step2Sprite);

            SetText(txtStep3, peta.step3Desc);
            SetImage(imgStep3, peta.step3Sprite);

            SetText(txtStep4, peta.step4Desc);
            SetImage(imgStep4, peta.step4Sprite);

            SetText(txtStep5, peta.step5Desc);
            SetImage(imgStep5, peta.step5Sprite);
        }

        // TAB 3: Kontrol
        var kontrol = contentData.tabKontrol;
        if (kontrol != null)
        {
            SetText(txtKontrolWASD, kontrol.kontrolWASD);
            SetImage(imgKontrolWASD, kontrol.kontrolWASDSprite);

            SetText(txtKontrolE, kontrol.kontrolE);
            SetImage(imgKontrolE, kontrol.kontrolESprite);

            SetText(txtKontrolEsc, kontrol.kontrolEsc);
            SetImage(imgKontrolEsc, kontrol.kontrolEscSprite);

            SetText(txtCombinerKlikKiri, kontrol.combinerKlikKiriDesc);
            SetImage(imgCombinerKlikKiri, kontrol.combinerKlikKiriSprite);

            SetText(txtCombinerKlikKanan, kontrol.combinerKlikKananDesc);
            SetImage(imgCombinerKlikKanan, kontrol.combinerKlikKananSprite);

            SetText(txtCombinerKlikGaris, kontrol.combinerKlikGarisDesc);
            SetImage(imgCombinerKlikGaris, kontrol.combinerKlikGarisSprite);

            SetText(txtCombinerTip, kontrol.combinerTip);
            SetImage(imgCombinerTip, kontrol.combinerTipSprite);
        }

        // TAB 4: Skor
        var skor = contentData.tabSkor;
        if (skor != null)
        {
            SetText(txtSkorBintang3, skor.skorbintang3Desc);
            SetImage(imgSkorBintang3, skor.skorbintang3Sprite);

            SetText(txtSkorBintang2, skor.skorbintang2Desc);
            SetImage(imgSkorBintang2, skor.skorbintang2Sprite);

            SetText(txtSkorBintang1, skor.skorbintang1Desc);
            SetImage(imgSkorBintang1, skor.skorbintang1Sprite);

            SetText(txtLeaderboardGlobal, skor.leaderboardGlobalDesc);
            SetImage(imgLeaderboardGlobal, skor.leaderboardGlobalSprite);

            SetText(txtLeaderboardLevel, skor.leaderboardLevelDesc);
            SetImage(imgLeaderboardLevel, skor.leaderboardLevelSprite);
        }
    }

    // Helper: set teks hanya jika reference tidak null
    private void SetText(TextMeshProUGUI target, string value)
    {
        if (target != null)
            target.text = value;
    }

    // Helper: set image sprite hanya jika reference dan sprite tidak null
    private void SetImage(Image target, Sprite sprite)
    {
        if (target != null)
        {
            if (sprite != null)
            {
                target.sprite = sprite;
                target.gameObject.SetActive(true);
            }
            else
            {
                target.gameObject.SetActive(false); // Sembunyikan jika gambar tidak tersedia
            }
        }
    }
}
