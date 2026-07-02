using UnityEngine;
using TMPro;
using UnityEngine.UI; 

public class UzayliMusteri : MonoBehaviour
{
    [Header("UI Elemanları")]
    public GameObject diyalogBalonu;
    public TextMeshProUGUI siparisMetni;
    public Slider zamanSlider;

    [Header("Zaman Ayarları")]
    public float toplamSure = 60f; 
    private float kalanSure;
    private bool zamanSayiyorMu = false;

    [Header("Hareket Ayarları")]
    public float yürümeHizi = 2f;
    public float suzulmeHizi = 10f; 
    public float suzulmeMiktari = 0.2f; 

    private Vector3 hedef;
    private bool yürüyorMu = false;
    private bool varincaSiparisVer = false;
    private float baslangicY;

    void Start()
    {
        baslangicY = transform.position.y;

        if (siparisMetni == null) 
            siparisMetni = GetComponentInChildren<TextMeshProUGUI>();
        
        if (diyalogBalonu == null)
        {
            Transform canvasTrans = transform.Find("Canvas");
            if (canvasTrans != null) diyalogBalonu = canvasTrans.gameObject;
        }

        
        if (diyalogBalonu != null)
        {
            diyalogBalonu.transform.localRotation = Quaternion.identity; 
            diyalogBalonu.transform.localEulerAngles = new Vector3(0, 180, 0); 
            diyalogBalonu.SetActive(false);
        }

        
        if (zamanSlider != null)
        {
            zamanSlider.maxValue = toplamSure;
            zamanSlider.value = toplamSure;
            zamanSlider.gameObject.SetActive(false); 
        }
    }

    void Update()
    {
       
        if (zamanSayiyorMu)
        {
            kalanSure -= Time.deltaTime; 
            if (zamanSlider != null)
            {
                zamanSlider.value = kalanSure;
            }

            
            if (kalanSure <= 0)
            {
                zamanSayiyorMu = false;
                MusteriSureBittiGidiyor();
            }
        }

    
        if (yürüyorMu)
        {
            float adim = yürümeHizi * Time.deltaTime;
            Vector3 yeniPoz = Vector3.MoveTowards(transform.position, hedef, adim);
            yeniPoz.y = baslangicY + Mathf.Sin(Time.time * suzulmeHizi) * suzulmeMiktari;
            transform.position = yeniPoz;

            Vector3 yon = hedef - transform.position;
            yon.y = 0; 
            if (yon != Vector3.zero)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(yon), 0.1f);
            }

            if (Vector3.Distance(new Vector3(transform.position.x, 0, transform.position.z), 
                                new Vector3(hedef.x, 0, hedef.z)) < 0.5f)
            {
                yürüyorMu = false;
                transform.position = new Vector3(transform.position.x, baslangicY, transform.position.z);

                if (varincaSiparisVer) {
                    transform.rotation = Quaternion.Euler(0, 90, 0); 
                    FindObjectOfType<SiparisYoneticisi>().YeniSiparisVer();
                } else {
                    // Çıkışa ulaştığında objeyi yok et
                    Destroy(gameObject);
                }
            }
        }
    }

    public void Yuru(Vector3 yeniHedef, bool siparis)
    {
        hedef = yeniHedef;
        yürüyorMu = true;
        varincaSiparisVer = siparis;

        // --- GİDERKEN BALONU KAPAT VE ZAMANI DURDUR ---
        if (siparis == false)
        {
            zamanSayiyorMu = false; 
            if (diyalogBalonu != null)
            {
                diyalogBalonu.SetActive(false);
            }
        }
    }

    public void SiparisIste(string istenenIksir)
    {
        if (diyalogBalonu != null) diyalogBalonu.SetActive(true);
        if (siparisMetni != null)
        {
            siparisMetni.text = "Galaksi yolculuğuna çıkıyorum, ama bana bir " + istenenIksir + " lazım.";
        }

        // --- YENİ EKLENDİ: Sipariş istenince süre başlasın ve bar görünsün ---
        kalanSure = toplamSure;
        zamanSayiyorMu = true;
        if (zamanSlider != null)
        {
            zamanSlider.gameObject.SetActive(true); 
        }
    }

    public void SevinVeGit() 
    { 
        zamanSayiyorMu = false; // Sipariş doğruysa zamanı durdur
        if (siparisMetni != null) siparisMetni.text = "Mükemmel!"; 
    }
    
    public void KizVeGit() 
    { 
        zamanSayiyorMu = false; // Sipariş yanlışsa zamanı durdur
        if (siparisMetni != null) siparisMetni.text = "Bu ne? İstemem!"; 
    }

    // --- YENİ EKLENDİ: DIŞ KODLARA BAĞIMLI OLMAYAN MÜHENDİSLİK FONKSİYONU ---
    private void MusteriSureBittiGidiyor()
    {
        if (siparisMetni != null) siparisMetni.text = "Çok yavaşsın, gidiyorum!";
        
        // Uzaylı tezgaha gelmek için hangi noktadan yola çıktıysa (Giriş noktası), 
        // süresi bittiğinde hiçbir yere sormadan o noktaya (0,0,0 yönüne) geri dönüp gider.
        Yuru(Vector3.zero, false); 
    }
}