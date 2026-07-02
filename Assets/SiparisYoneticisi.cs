using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class SiparisYoneticisi : MonoBehaviour
{
    [Header("Müşteri Havuzu")]
    public List<GameObject> uzayliPrefableri; 
    
    [Header("Noktalar")]
    public Transform girisNoktasi;
    public Transform tezgahNoktasi;
    public Transform cikisNoktasi;

    [Header("UI ve Puan Sistemi")]
    public TextMeshProUGUI puanMetni;
    public TextMeshProUGUI oyunSonuMetni; 
    public int puan = 0;
    private int tamamlananOyunSayisi = 0;
    private const int MAKS_OYUN = 5;
    private bool oyunBitti = false;

    private GameObject suAnkiUzayliObjesi;
    private UzayliMusteri aktifScript;
    private string suAnkiSiparis;

    private List<string> iksirListesi = new List<string> { 
        "Kızıl Dev Patlaması", "Satürn Halkası", "Plazma Çekirdeği", "Kozmik Buz", "Nebula Rüyası" 
    };

    void Start()
    {
        if (oyunSonuMetni != null) oyunSonuMetni.gameObject.SetActive(false);
        if (puanMetni != null) puanMetni.text = "Puan: 0";
        YeniMusteriGelsin();
    }

    public void YeniMusteriGelsin()
    {
        if (oyunBitti || tamamlananOyunSayisi >= MAKS_OYUN) return;
        if (suAnkiUzayliObjesi != null || uzayliPrefableri.Count == 0) return;

        int rastgeleSira = Random.Range(0, uzayliPrefableri.Count);
        suAnkiUzayliObjesi = Instantiate(uzayliPrefableri[rastgeleSira], girisNoktasi.position, Quaternion.identity);
        aktifScript = suAnkiUzayliObjesi.GetComponent<UzayliMusteri>();
        
        if (aktifScript != null) aktifScript.Yuru(tezgahNoktasi.position, true);
    }

    public void SiparisKontrolEt(string uretilenIksirIsmi)
    {
        if (aktifScript == null || oyunBitti) return;

        tamamlananOyunSayisi++;
        string temizIsim = uretilenIksirIsmi.Replace("(Clone)", "").Trim();

        if (temizIsim == suAnkiSiparis)
        {
            puan += 10;
            aktifScript.SevinVeGit();
        }
        else
        {
            puan -= 3;
            aktifScript.KizVeGit();
        }

        if (puanMetni != null) puanMetni.text = "Puan: " + puan;
        
        if (tamamlananOyunSayisi >= MAKS_OYUN)
        {
            oyunBitti = true;
            // Mevcut müşteriyi gitmeye zorla ve 1 saniye sonra ekranı kilitle
            Invoke("OyunSonuKontrol", 1.5f);
        }
        else
        {
            Invoke("MevcutMusteriGitsin", 2f);
        }
    }

    void OyunSonuKontrol()
    {
        // 1. Her türlü bekleyen işlemi durdur
        CancelInvoke();

        // 2. Sahnedeki son uzaylıyı temizle (Ekranın ortasında kalmasın)
        if (suAnkiUzayliObjesi != null) Destroy(suAnkiUzayliObjesi);

        if (oyunSonuMetni == null) return;

        // 3. Yazıyı göster
        oyunSonuMetni.gameObject.SetActive(true);

        if (puan < 24)
        {
            oyunSonuMetni.text = "ELENDİN! TEKRAR DENE";
            oyunSonuMetni.color = Color.red;
            // Süreyi 10 saniye yaptım ki yazıyı görebildiğinden emin olalım
            Invoke("RestartGame", 10f); 
        }
        else
        {
            oyunSonuMetni.text = "TEBRİKLER ŞEF!\nPuanın: " + puan + "\nUzay Barı Seninle Gurur Duyuyor!";
            oyunSonuMetni.color = Color.green;
            // Kazanınca restart atmasın, durdurduk.
        }
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void YeniSiparisVer() {
        if (oyunBitti) return;
        int rastgeleIndex = Random.Range(0, iksirListesi.Count);
        suAnkiSiparis = iksirListesi[rastgeleIndex];
        if (aktifScript != null) aktifScript.SiparisIste(suAnkiSiparis);
    }

    public void MevcutMusteriGitsin() {
        if (oyunBitti) return;
        if (aktifScript != null) {
            aktifScript.Yuru(cikisNoktasi.position, false);
            aktifScript = null;
            suAnkiUzayliObjesi = null;
            Invoke("YeniMusteriGelsin", 3f);
        }
    }
}