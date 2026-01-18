using UnityEngine;

public class ScooterMovement : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 15f;
    public float rotateSpeed = 100f;
    public float jumpForce = 10f;
    public LayerMask groundLayer;

    [Header("References")]
    public Transform groundCheck; // Masukkan object 'GroundCheck' dari prefab
    public Animator animator;     // Masukkan Animator dari 'scooter yamna (4)'
    
    private Rigidbody rb;
    private bool isGrounded;
    private bool isGrinding = false; // Status apakah sedang grind atau tidak

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Jika lupa memasukkan manual, script akan mencari otomatis
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // Deteksi Tanah (SphereCast kecil di posisi GroundCheck)
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, groundLayer);

        // Jika sedang Grind, kontrol pergerakan diambil alih oleh TrickSystem
        if (!isGrinding) 
        {
            HandleStandardMovement();
        }
    }

    void HandleStandardMovement()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // 1. Rotasi
        transform.Rotate(0, h * rotateSpeed * Time.deltaTime, 0);

        // 2. Maju (Physics based velocity)
        Vector3 vel = transform.forward * v * moveSpeed;
        vel.y = rb.linearVelocity.y; // Pertahankan gravitasi
        rb.linearVelocity = vel;

        // 3. Lompat
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump(jumpForce);
        }

        // 4. Animasi Jalan/Idle
        UpdateAnimations(h, v);
    }

    void UpdateAnimations(float h, float v)
    {
        if (animator == null) return;

        // Logika animasi sederhana berdasarkan input
        if (isGrounded)
        {
            if (h > 0.1f) animator.Play("Armature|drift kanan");
            else if (h < -0.1f) animator.Play("Armature|drift kiri");
            else animator.Play("Armature|idle");
        }
        else
        {
            animator.Play("Armature|lompat");
        }
    }

    // --- FUNGSI PUBLIK UNTUK DIAKSES SCRIPT TRICK ---

    public void Jump(float force)
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z); // Reset Y velocity
        rb.AddForce(Vector3.up * force, ForceMode.Impulse);
    }

    public void SetGrindingState(bool state)
    {
        isGrinding = state;
        rb.useGravity = !state; // Matikan gravitasi saat grind
        
        if (state)
        {
            rb.linearVelocity = Vector3.zero; // Reset fisika saat mulai grind
        }
    }

    // Fungsi untuk mendorong player maju otomatis saat grind
    public void ApplyGrindVelocity(Vector3 direction, float speed)
    {
        rb.linearVelocity = direction * speed;
    }
}