using UnityEngine;

public class ProjectileLogic : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 5f; // Hancur otomatis setelah 5 detik
    public GameObject owner; // Pemilik item (agar tidak meledak saat baru spawn)

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Memberi gaya dorong ke depan
        rb.linearVelocity = transform.forward * speed;
        
        // Hancurkan object setelah beberapa detik agar tidak memenuh-menuhi memori
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Hindari tabrakan dengan penembak sendiri
        if (collision.gameObject == owner) return;

        // Cek jika menabrak Player lain (Pastikan PlayerKart punya tag "Player")
        if (collision.gameObject.CompareTag("Player"))
        {
            // Ambil script controller skuter lawan
            // Ganti 'NamaScriptControllerAnda' dengan nama asli script di PlayerKart
            // (Script yang punya variable kecepatan, kecepatanPutar, dll)
            var enemyKart = collision.gameObject.GetComponent<ScooterController>(); 
            
            if (enemyKart != null)
            {
                // Panggil fungsi efek kena hit (lihat Langkah 4)
                enemyKart.KenaSerangan(); 
            }

            // Hancurkan projectile setelah kena
            Destroy(gameObject);
            
            // Opsional: Spawn partikel ledakan di sini
        }
        else 
        {
            // Jika kena tembok, hancur saja
            Destroy(gameObject);
        }
    }
}