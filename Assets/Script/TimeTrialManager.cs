using UnityEngine;
using TMPro;
using System.Collections; // WAJIB ADA untuk fitur jeda waktu (Coroutine)

public class TimeTrialManager : MonoBehaviour
{
    [Header("--- Settings ---")]
    public float batasanWaktu = 120f; 
    public Transform titikStart;      
    public Transform player;          
    
    [Header("--- UI References ---")]
    public TMP_Text textTimer;        
    public GameObject finishUI;       // Masukkan objek Gambar FINISH ke sini
    public float durasiGambarMuncul = 3f; // Berapa detik gambar muncul?

    private float sisaWaktu;
    private bool gameBerjalan = false;

    void Start()
    {
        MulaiGame();
    }

    void Update()
    {
        if (gameBerjalan)
        {
            sisaWaktu -= Time.deltaTime;
            
            float menit = Mathf.FloorToInt(sisaWaktu / 60);
            float detik = Mathf.FloorToInt(sisaWaktu % 60);
            textTimer.text = string.Format("{0:00}:{1:00}", menit, detik);

            // Ubah warna jadi merah kalau waktu tinggal dikit (opsional)
            if (sisaWaktu < 10) textTimer.color = Color.red;
            else textTimer.color = Color.white;

            if (sisaWaktu <= 0)
            {
                sisaWaktu = 0;
                GameOver();
            }
        }
    }

    public void MulaiGame()
    {
        sisaWaktu = batasanWaktu;
        gameBerjalan = true;
        textTimer.color = Color.white;
        
        // Sembunyikan gambar finish saat mulai
        if(finishUI != null) finishUI.SetActive(false);
        
        ResetPosisiPemain();
        Debug.Log("Game Dimulai!");
    }

    public void PlayerFinish()
    {
        if (gameBerjalan) 
        {
            gameBerjalan = false;
            textTimer.color = Color.green; 
            
            // --- LOGIKA GAMBAR MUNCUL ---
            if(finishUI != null)
            {
                finishUI.SetActive(true); // Munculkan gambar
                StartCoroutine(SembunyikanGambarNanti()); // Mulai hitung mundur untuk sembunyi
            }
            
            Debug.Log("BERHASIL! Sampai di Finish.");
        }
    }

    // Fungsi khusus untuk menunggu (Coroutine)
    IEnumerator SembunyikanGambarNanti()
    {
        // Tunggu selama sekian detik (misal 3 detik)
        yield return new WaitForSeconds(durasiGambarMuncul);
        
        // Setelah menunggu, sembunyikan gambar
        if(finishUI != null) finishUI.SetActive(false);

        // Opsi Tambahan: Kalau mau otomatis restart setelah gambar hilang, buka komen di bawah:
        // MulaiGame(); 
    }

    void GameOver()
    {
        Debug.Log("GAGAL! Waktu Habis. Reset ke Start.");
        MulaiGame(); 
    }

    void ResetPosisiPemain()
    {
        player.position = titikStart.position;
        player.rotation = titikStart.rotation;

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero; 
            rb.angularVelocity = Vector3.zero;
        }
    }
}