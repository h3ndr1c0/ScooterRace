using UnityEngine;
using System.Collections;

public class SpeedBox : MonoBehaviour
{
    [Header("--- Setting Item ---")]
    public float kekuatanBoost = 1.5f; // 1.5x lebih cepat
    public float durasiBoost = 3f;     // Selama 3 detik
    public float waktuRespawn = 5f;    // Kotak muncul lagi setelah 5 detik

    [Header("--- Visual ---")]
    public GameObject modelKotak;      // Masukkan Mesh/Gambar kotak ke sini
    public ParticleSystem efekPecah;   // (Opsional) Partikel saat diambil

    private Collider col;

    void Start()
    {
        col = GetComponent<Collider>();
    }

    void Update()
    {
        // Biar kotaknya berputar-putar cantik seperti di Mario Kart
        transform.Rotate(Vector3.up * 50 * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        // Cek apakah yang nabrak adalah Player
        // Kita cari komponen ScooterController di objek yang nabrak
        ScooterController player = other.GetComponentInParent<ScooterController>();

        if (player != null)
        {
            // 1. Berikan Efek Boost
            player.AktifkanBoost(kekuatanBoost, durasiBoost);

            // 2. Mainkan Efek (Jika ada)
            if(efekPecah != null) efekPecah.Play();

            // 3. Sembunyikan Kotak (Respawn System)
            StartCoroutine(RespawnKotak());
        }
    }

    IEnumerator RespawnKotak()
    {
        // Matikan visual dan collider (seolah-olah hancur)
        modelKotak.SetActive(false);
        col.enabled = false;

        // Tunggu
        yield return new WaitForSeconds(waktuRespawn);

        // Munculkan lagi
        modelKotak.SetActive(true);
        col.enabled = true;
    }
}