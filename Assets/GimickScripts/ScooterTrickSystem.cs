using UnityEngine;
using UnityEngine.UI;

public class ScooterTrickSystem : MonoBehaviour
{
    [Header("Pengaturan Trik")]
    public string railTag = "Rail";
    public float grindSpeed = 15f;      // Kecepatan grind sedikit dinaikkan
    public float jumpOutForce = 8f;
    public float scorePerSecond = 100f;
    
    [Header("Posisi Visual")]
    public float visualOffsetY = -0.63f; 

    [Header("Referensi Komponen")]
    public MonoBehaviour oldScooterController;
    public Animator animator;
    public Text scoreText;

    private Rigidbody rb;
    private bool isGrinding = false;
    private float currentScore = 0;
    
    // Untuk menyimpan arah rel saat ini
    private Vector3 currentRailDirection; 

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void LateUpdate() 
    {
        if (isGrinding)
        {
            HandleGrind();
            SyncVisualPosition();
        }

        if (scoreText != null)
            scoreText.text = "Score: " + Mathf.FloorToInt(currentScore).ToString();
    }

    void HandleGrind()
    {
        currentScore += scorePerSecond * Time.deltaTime;

        // --- PERBAIKAN ARAH GERAK ---
        // Alih-alih pakai transform.forward (yang bisa berubah karena rotasi skuter),
        // Kita paksa gerak lurus mengikuti arah hadap awal saat masuk rel
        // atau kita kunci velocity-nya.
        
        Vector3 vel = transform.forward * grindSpeed;
        rb.linearVelocity = new Vector3(vel.x, 0, vel.z); // Kunci Y biar melayang lurus

        // Input Lompat Keluar
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ExitGrind(true); 
        }
    }

    void SyncVisualPosition()
    {
        if (animator != null)
        {
            // Posisikan visual skuter di posisi bola + offset
            Vector3 targetPosition = transform.position + new Vector3(0, visualOffsetY, 0);
            animator.transform.position = targetPosition;

            // Kunci Rotasi Visual agar selalu tegak lurus (tidak miring2 aneh)
            Vector3 lookDir = rb.linearVelocity.normalized;
            lookDir.y = 0; 
            if (lookDir != Vector3.zero) 
            {
                animator.transform.rotation = Quaternion.LookRotation(lookDir);
            }
        }
    }

    // --- GANTI JADI TRIGGER (AGAR TIDAK MEMANTUL) ---
    
    void OnTriggerEnter(Collider other)
    {
        // 1. Cek Tag Rail
        // 2. Cek apakah kita tidak sedang grind
        if (other.CompareTag(railTag) && !isGrinding)
        {
            // 3. Cek Ketinggian (Opsional tapi bagus)
            // Pastikan player jatuh dari atas rel (posisi Y player > posisi Y pusat rel)
            // Ini mencegah player 'naik' rel dari bawah/samping secara tidak sengaja
            if (transform.position.y > other.bounds.min.y)
            {
                StartGrind();
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        // Saat keluar dari area trigger rail
        if (other.CompareTag(railTag) && isGrinding)
        {
            ExitGrind(false); // Keluar natural (jatuh)
        }
    }

    void StartGrind()
    {
        isGrinding = true;

        // Matikan controller lama
        if (oldScooterController != null) oldScooterController.enabled = false;

        // Reset semua gaya fisika yang tersisa (momentum tabrakan, dll)
        rb.linearVelocity = Vector3.zero; 
        rb.angularVelocity = Vector3.zero;

        // Setting Fisika Grind
        rb.useGravity = false;
        rb.isKinematic = false; // Tetap false agar bisa kita gerakkan lewat velocity
        
        // PENTING: Paksa skuter menghadap lurus ke depan rel (opsional, tergantung selera)
        // transform.rotation = Quaternion.LookRotation(new Vector3(transform.forward.x, 0, transform.forward.z));

        if (animator != null) animator.Play("Armature|idle");
    }

    void ExitGrind(bool doJump)
    {
        isGrinding = false;

        if (oldScooterController != null) oldScooterController.enabled = true;

        rb.useGravity = true;
        
        // Dorongan akhir
        if (doJump)
        {
            rb.AddForce(Vector3.up * jumpOutForce, ForceMode.Impulse);
            if (animator != null) animator.Play("Armature|lompat");
        }
        else
        {
            // Lempar sedikit ke depan saat rel habis agar tidak jatuh tegak lurus
            rb.linearVelocity = transform.forward * (grindSpeed * 0.5f);
            if (animator != null) animator.Play("Armature|idle");
        }
    }
}