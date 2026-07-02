using UnityEngine;

public class SiseTutucu : MonoBehaviour
{
    private Rigidbody rb;
    private bool tutuluyor = false;
    private float dinamikMesafe; // Tencereye göre hesaplanacak mesafe

    [Header("Referanslar")]
    public Transform tencereHizasi; // Unity'den 'UzayTenceresi' objesini buraya sürükle

    private Vector3 baslangicPozisyonu;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        baslangicPozisyonu = transform.position; 

        if (rb != null)
        {
            rb.useGravity = false;
            rb.linearDamping = 0.5f; 
            rb.angularDamping = 0.5f;
            rb.WakeUp(); 
            
            Vector3 rastgeleItis = Random.insideUnitSphere * 0.3f;
            rb.AddForce(rastgeleItis, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * 0.1f, ForceMode.Impulse);
        }
    }

    void OnMouseDown()
    {
        tutuluyor = true;
        rb.isKinematic = true;

        // --- HİZA HESAPLAMA ---
        if (tencereHizasi != null)
        {
            // Tencerenin kameraya olan uzaklığını hesapla
            dinamikMesafe = Vector3.Distance(tencereHizasi.position, Camera.main.transform.position);
        }
        else
        {
            // Eğer tencereyi sürüklemediysen varsayılan bir değer kullan
            dinamikMesafe = 1.5f; 
        }
    }

    void OnMouseUp()
    {
        tutuluyor = false;
        rb.isKinematic = false;
        rb.AddForce(Random.insideUnitSphere * 0.2f, ForceMode.Impulse);
    }

    void Update()
    {
        if (tutuluyor)
        {
            Vector3 farePos = Input.mousePosition;
            farePos.z = dinamikMesafe; // Şişe artık hep tencere derinliğinde!

            Vector3 hedefNokta = Camera.main.ScreenToWorldPoint(farePos);
            transform.position = hedefNokta;
        }
        else
        {
            transform.Rotate(Vector3.up * 10f * Time.deltaTime, Space.Self);
        }
    }

    public void YerineDon()
    {
        tutuluyor = false;
        if (rb != null)
        {
            rb.isKinematic = true; 
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        transform.position = baslangicPozisyonu;
        Invoke("FizigiAc", 0.5f);
    }

    void FizigiAc() { if (rb != null && !tutuluyor) rb.isKinematic = false; }
}