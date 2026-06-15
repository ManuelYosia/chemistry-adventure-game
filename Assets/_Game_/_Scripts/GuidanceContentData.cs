using UnityEngine;

/// <summary>
/// GuidanceContentData.cs
/// ScriptableObject untuk menyimpan semua teks konten dan visual panduan.
/// Memudahkan pengeditan teks dan gambar tanpa harus masuk ke script.
///
/// Cara membuat:
///   Klik kanan di Project window → Create → Chemistry Adventure → Guidance Content Data
/// </summary>
[CreateAssetMenu(fileName = "GuidanceContentData", menuName = "Chemistry Adventure/Guidance Content Data")]
public class GuidanceContentData : ScriptableObject
{
    [System.Serializable]
    public class TabIkatanKimiaData
    {
        [TextArea(3, 6)]
        public string ikatanKimiaIntro =
            "Semua zat tersusun dari atom-atom yang saling terhubung melalui IKATAN KIMIA. " +
            "Setiap atom berusaha memiliki 8 elektron di kulit terluar (kaidah oktet) agar menjadi stabil.";
        public Sprite ikatanKimiaIntroSprite;

        [TextArea(2, 4)]
        public string ikatanIonDesc =
            "Terjadi antara logam dan nonlogam. Atom logam melepas elektron, nonlogam menerimanya.\nContoh: NaCl (garam dapur)";
        public Sprite ikatanIonSprite;

        [TextArea(2, 4)]
        public string ikatanKovalenDesc =
            "Terjadi antara sesama nonlogam. Kedua atom berbagi elektron bersama-sama.\nContoh: H2O (air), O2 (oksigen)";
        public Sprite ikatanKovalenSprite;

        [TextArea(2, 4)]
        public string ikatanLogamDesc =
            "Terjadi antar atom logam. Elektron valensi mengalir bebas seperti lautan elektron.\nContoh: Fe (besi), Cu (tembaga)";
        public Sprite ikatanLogamSprite;

        [TextArea(2, 4)]
        public string ikatanTunggalDesc =
            "2 atom berbagi 1 pasang elektron (2 elektron). Ikatan paling umum dan termudah.\nContoh: H2, HCl, CH4, H2O";
        public Sprite ikatanTunggalSprite;

        [TextArea(2, 4)]
        public string ikatanRangkap2Desc =
            "2 atom berbagi 2 pasang elektron (4 elektron). Ikatan lebih kuat dari tunggal.\nContoh: O2, CO2, C2H4";
        public Sprite ikatanRangkap2Sprite;

        [TextArea(2, 4)]
        public string ikatanRangkap3Desc =
            "2 atom berbagi 3 pasang elektron (6 elektron). Ikatan terkuat dan paling menantang.\nContoh: N2, C2H2";
        public Sprite ikatanRangkap3Sprite;

        [TextArea(2, 4)]
        public string ikatanTip =
            "Semakin banyak garis ikatan = semakin kuat ikatannya, tapi semakin menantang untuk dibentuk!";
        public Sprite ikatanTipSprite;
    }

    [System.Serializable]
    public class TabPetaLevelData
    {
        [TextArea(2, 4)]
        public string petaIntro =
            "Ada 3 wilayah petualangan, masing-masing berfokus pada jenis ikatan yang berbeda. Setiap wilayah memiliki 5 level.";
        public Sprite petaIntroSprite;

        [TextArea(2, 4)]
        public string zonaSekolahDesc =
            "Zona Ikatan Tunggal\nH2, HCl, H2O, CH4\nTingkat: PEMULA";
        public Sprite zonaSekolahSprite;

        [TextArea(2, 4)]
        public string zonaKotaDesc =
            "Zona Ikatan Rangkap Dua\nO2, CO2, C2H4\nTingkat: MENENGAH";
        public Sprite zonaKotaSprite;

        [TextArea(2, 4)]
        public string zonaHutanDesc =
            "Zona Ikatan Rangkap Tiga\nN2, C2H2\nTingkat: MAHIR";
        public Sprite zonaHutanSprite;

        [TextArea(2, 4)]
        public string step1Desc =
            "Professor Arden menjelaskan senyawa yang harus dibuat di level ini.";
        public Sprite step1Sprite;

        [TextArea(2, 4)]
        public string step2Desc =
            "Jelajahi area menggunakan WASD. Dekati unsur dan tekan E untuk mengambilnya.";
        public Sprite step2Sprite;

        [TextArea(2, 4)]
        public string step3Desc =
            "Bawa unsur ke mesin Combiner, tekan E, lalu susun dan hubungkan atom-atom menjadi senyawa yang benar.";
        public Sprite step3Sprite;

        [TextArea(2, 4)]
        public string step4Desc =
            "Setelah senyawa berhasil dibuat, jawab pertanyaan dari Professor untuk menyelesaikan level.";
        public Sprite step4Sprite;

        [TextArea(2, 4)]
        public string step5Desc =
            "Evaluasi akhir zona. Semua senyawa yang sudah dipelajari diuji sekaligus. Selesaikan untuk membuka wilayah berikutnya!";
        public Sprite step5Sprite;
    }

    [System.Serializable]
    public class TabKontrolData
    {
        public string kontrolWASD = "Gerakkan karakter";
        public Sprite kontrolWASDSprite;
        public string kontrolE = "Interaksi / ambil item";
        public Sprite kontrolESprite;
        public string kontrolEsc = "Keluar / pause";
        public Sprite kontrolEscSprite;

        [TextArea(2, 4)]
        public string combinerKlikKiriDesc =
            "Pindahkan atom ke posisi yang diinginkan di dalam panel.";
        public Sprite combinerKlikKiriSprite;

        [TextArea(2, 4)]
        public string combinerKlikKananDesc =
            "Mulai menghubungkan atom. Seret ke atom lain untuk membentuk ikatan.";
        public Sprite combinerKlikKananSprite;

        [TextArea(2, 4)]
        public string combinerKlikGarisDesc =
            "Hapus ikatan antara dua atom.";
        public Sprite combinerKlikGarisSprite;

        [TextArea(2, 4)]
        public string combinerTip =
            "Jumlah garis ikatan harus sesuai jenisnya: tunggal = 1 garis, rangkap dua = 2 garis, rangkap tiga = 3 garis. Salah? Klik garisnya untuk hapus dan coba lagi!";
        public Sprite combinerTipSprite;
    }

    [System.Serializable]
    public class TabSkorData
    {
        [TextArea(2, 4)]
        public string skorbintang3Desc =
            "Jawaban benar semua, waktu cepat, senyawa langsung tepat.";
        public Sprite skorbintang3Sprite;

        [TextArea(2, 4)]
        public string skorbintang2Desc =
            "Ada beberapa kesalahan kecil atau waktu agak lama.";
        public Sprite skorbintang2Sprite;

        [TextArea(2, 4)]
        public string skorbintang1Desc =
            "Level selesai, tapi masih banyak yang bisa diperbaiki.";
        public Sprite skorbintang1Sprite;

        [TextArea(2, 4)]
        public string leaderboardGlobalDesc =
            "Peringkat seluruh pemain berdasarkan total skor dari semua level.";
        public Sprite leaderboardGlobalSprite;

        [TextArea(2, 4)]
        public string leaderboardLevelDesc =
            "Siapa yang paling tinggi di level tertentu? Buktikan kemampuanmu!";
        public Sprite leaderboardLevelSprite;
    }

    [Header("─── TABS DATA ───")]
    public TabIkatanKimiaData tabIkatanKimia = new TabIkatanKimiaData();
    public TabPetaLevelData tabPetaLevel = new TabPetaLevelData();
    public TabKontrolData tabKontrol = new TabKontrolData();
    public TabSkorData tabSkor = new TabSkorData();
}
