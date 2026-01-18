using UnityEngine;
using UnityEngine.UI; // Untuk menampilkan Skor nanti

public class ScooterTrickController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 10f;
    public float jumpForce = 7f;
    public float rotateSpeed = 100f;

    [Header("Grind Settings")]
    public float grindSpeed = 15f;
    public float grindScorePerSecond = 100f;
    public LayerMask railLayer; // Set ini ke Layer dimana Rail berada

    [Header("Components")]
    public Animator animator; // Masukkan Animator dari 'scooter yamna'
    public Text scoreText;    // Masukkan UI Text untuk skor

    private Rigidbody rb;
    private bool isGrounded;
    private bool isGrinding;
    private float currentScore;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Pastikan nama animasi sesuai dengan yang ada di FBX kamu
        // Contoh: "Armature|idle", "Armature|lompat"
    }

    void Update()
    {
        if (isGrinding)
        {
            HandleGrind();
        }
        else
        {
            HandleMovement();
        }

        // Update UI Skor
        if (scoreText != null)
            scoreText.text = "Score: " + Mathf.FloorToInt(currentScore).ToString();
    }

    void HandleMovement()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // Rotasi
        transform.Rotate(0, h * rotateSpeed * Time.deltaTime, 0);

        // Maju
        Vector3 moveDir = transform.forward * v * moveSpeed;
        moveDir.y = rb.linearVelocity.y; // Pertahankan gravitasi
        rb.linearVelocity = moveDir;

        // Animasi Drift (Opsional, memicu animasi drift dari FBX kamu)
        if (h > 0.1f) animator.Play("Armature|drift kanan");
        else if (h < -0.1f) animator.Play("Armature|drift kiri");
        else if (!isGrinding) animator.Play("Armature|idle");

        // Lompat
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            animator.Play("Armature|lompat");
            isGrounded = false;
        }
    }

    // --- LOGIKA GRIND (TRICK) ---
    void OnCollisionEnter(Collision collision)
    {
        isGrounded = true;

        // Cek jika menabrak objek dengan Tag "Rail"
        if (collision.gameObject.CompareTag("Rail"))
        {
            StartGrind(collision.gameObject);
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Rail"))
        {
            StopGrind();
        }
    }

    void StartGrind(GameObject rail)
    {
        isGrinding = true;
        rb.useGravity = false; // Matikan gravitasi biar nempel di rail
        
        // EFEK VISUAL 50-50 GRIND:
        // Kita miringkan sedikit atau kunci rotasi skuter agar sejajar rail
        // Di sini kita pakai logika simpel: kunci posisi Y agar tidak jatuh
        
        animator.Play("Armature|idle"); // Atau buat pose diam
        Debug.Log("50-50 Grind Started!");
    }

    void HandleGrind()
    {
        // Gerakkan player maju otomatis sepanjang rail
        rb.linearVelocity = transform.forward * grindSpeed;

        // Tambah Poin
        currentScore += grindScorePerSecond * Time.deltaTime;

        // Lompat keluar dari Grind
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StopGrind();
            rb.AddForce(Vector3.up * jumpForce * 1.5f, ForceMode.Impulse);
            animator.Play("Armature|lompat");
        }
    }

    void StopGrind()
    {
        isGrinding = false;
        rb.useGravity = true; // Nyalakan gravitasi lagi
    }
}