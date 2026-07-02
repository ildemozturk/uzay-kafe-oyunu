using UnityEngine;

public class AsciHareket : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float yürümeHızı = 4.0f;
    public float bakışHızı = 60.0f;

    private Transform kamera;
    private float dikeyBakış = 0f;
    private CharacterController controller; 

    void Start()
    {
        kamera = GetComponentInChildren<Camera>().transform;
        
        // Sahnede eklediğin Character Controller bileşenini otomatik bulur
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        // 1. FARENİN SAĞ TIKIYLA ETRAFA BAKIŞ (Kafa Çevirme)
        if (Input.GetMouseButton(1)) 
        {
            float fareX = Input.GetAxis("Mouse X") * bakışHızı * Time.deltaTime;
            float fareY = Input.GetAxis("Mouse Y") * bakışHızı * Time.deltaTime;

            dikeyBakış -= fareY;
            dikeyBakış = Mathf.Clamp(dikeyBakış, -60f, 60f); 
            kamera.localRotation = Quaternion.Euler(dikeyBakış, 0f, 0f);

            transform.Rotate(Vector3.up * fareX);
        }

        // Klavye Ok Tuşları Sadece Kafayı Çevirir
        bool okTuslarinaBasiliyorMu = Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow);

        if (Input.GetKey(KeyCode.UpArrow)) dikeyBakış -= bakışHızı * Time.deltaTime;
        if (Input.GetKey(KeyCode.DownArrow)) dikeyBakış += bakışHızı * Time.deltaTime;
        dikeyBakış = Mathf.Clamp(dikeyBakış, -60f, 60f);

        // 🚨 SIFIRLANMA SORUNUNU ÇÖZEN IF KONTROLÜ
        if (okTuslarinaBasiliyorMu || Input.GetMouseButton(1))
        {
            kamera.localRotation = Quaternion.Euler(dikeyBakış, 0f, 0f);
        }

        if (Input.GetKey(KeyCode.RightArrow)) transform.Rotate(0, bakışHızı * Time.deltaTime, 0);
        if (Input.GetKey(KeyCode.LeftArrow)) transform.Rotate(0, -bakışHızı * Time.deltaTime, 0);


        // 2. DOĞRU FİZİKSEL HAREKET (Duvarları Tanıyan Kısım)
        if (controller != null && controller.enabled)
        {
            Vector3 hareketYonu = Vector3.zero;

            // Kameranın yönünü referans alıyoruz (Eksen kaymasını önler)
            Vector3 kameraIleri = kamera.forward;
            Vector3 kameraSag = kamera.right;
            kameraIleri.y = 0;
            kameraSag.y = 0;
            kameraIleri.Normalize();
            kameraSag.Normalize();

            // Tuş atamaları
            if (Input.GetKey(KeyCode.W)) hareketYonu += kameraIleri;
            if (Input.GetKey(KeyCode.S)) hareketYonu -= kameraIleri;
            if (Input.GetKey(KeyCode.A)) hareketYonu -= kameraSag; 
            if (Input.GetKey(KeyCode.D)) hareketYonu += kameraSag; 

            // Hareketi doğrudan Character Controller'a yaptırıyoruz. 
            controller.Move(hareketYonu.normalized * yürümeHızı * Time.deltaTime);
        }
    }
}