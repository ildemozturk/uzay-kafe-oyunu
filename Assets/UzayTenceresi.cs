using UnityEngine;
using System.Collections.Generic;

public class UzayTenceresi : MonoBehaviour
{
    public List<string> icindekiler = new List<string>();
    
    [Header("Galaktik İçecekler")]
    public GameObject Spell_Red;         // Kızıl Dev Patlaması
    public GameObject Spell_Orange;      // Satürn Halkası
    public GameObject Spell_DarkYellow;  // Plazma Çekirdeği
    public GameObject Spell_LightBlue;   // Kozmik Buz
    public GameObject Spell_LightPink;   // Nebula Rüyası
    public GameObject Spell_DarkPink;    // Karadelik Tortusu (Hata)

    [Header("Görsel Efektler")]
    public GameObject basariIsigi; 
    public GameObject hataEfekti;  

    [Header("Sipariş Sistemi Bağlantısı")]
    public SiparisYoneticisi siparisSistemi;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Malzeme")) 
        {
            string malzemeAdi = other.gameObject.name.Replace("(Clone)", "").Trim();
            icindekiler.Add(malzemeAdi);
            Debug.Log("Kazana Girdi: " + malzemeAdi);
            
            SiseTutucu tutucu = other.gameObject.GetComponent<SiseTutucu>();
            if (tutucu != null)
            {
                tutucu.YerineDon(); 
            }
            else
            {
                Destroy(other.gameObject); 
            }

            if (icindekiler.Count == 2)
            {
                Karistir();
            }
        }
    }

    void Karistir()
    {
        // 2, 3, 4, 7, 8 ve 10 numaralı şişelerle özel tarifler:
        
        if (icindekiler.Contains("Bottle2_4K") && icindekiler.Contains("Bottle10_4K"))
            Uret(Spell_Red, "Kızıl Dev Patlaması");
            
        else if (icindekiler.Contains("Bottle3_4K") && icindekiler.Contains("Bottle4_4K"))
            Uret(Spell_Orange, "Satürn Halkası");
            
        else if (icindekiler.Contains("Bottle7_4K") && icindekiler.Contains("Bottle8_4K"))
            Uret(Spell_DarkYellow, "Plazma Çekirdeği");
            
        else if (icindekiler.Contains("Bottle2_4K") && icindekiler.Contains("Bottle7_4K"))
            Uret(Spell_LightBlue, "Kozmik Buz");
            
        else if (icindekiler.Contains("Bottle3_4K") && icindekiler.Contains("Bottle10_4K"))
            Uret(Spell_LightPink, "Nebula Rüyası");
            
        else
            Uret(Spell_DarkPink, "Karadelik Tortusu");

        icindekiler.Clear(); 
    }

    // Üret fonksiyonuna bir de 'havaliAd' parametresi ekledik
    void Uret(GameObject sonuc, string havaliAd)
    {
        if(sonuc != null)
        {
            if(basariIsigi != null) 
            {
                Instantiate(basariIsigi, transform.position + Vector3.up * 0.1f, Quaternion.identity);
            }

            GameObject yeniSise = Instantiate(sonuc, transform.position + Vector3.up * 0.5f, Quaternion.identity);
            
            // İşte sihir burada: Prefab'in oyun içindeki ismini havalı isimle değiştiriyoruz
            yeniSise.name = havaliAd;

            Rigidbody rb = yeniSise.GetComponent<Rigidbody>();
            if(rb != null)
            {
                rb.AddForce(Vector3.up * 1.5f, ForceMode.Impulse);
            }

            if (siparisSistemi != null)
            {
                // Sipariş yöneticisine artık "Spell_Red" değil, "Kızıl Dev Patlaması" gidiyor!
                siparisSistemi.SiparisKontrolEt(havaliAd);
            }
        }
        else
        {
            if(hataEfekti != null) Instantiate(hataEfekti, transform.position, Quaternion.identity);
        }
    }
}