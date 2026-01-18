using UnityEngine;

public class ScooterController : MonoBehaviour
{
    [Header("--- Setting Performa ---")]
    public float kecepatan = 60f;
    public float kecepatanPutar = 180f;
    [Tooltip("Kekuatan lompat (Velocity Change).")]
    public float kekuatanLompat = 8f; 
    public float downForce = 50f; 

    [Header("--- Setting Akselerasi (BARU) ---")]
    [Tooltip("Seberapa cepat mencapai top speed (Semakin kecil = makin lambat naik)")]
    public float lajuAkselerasi = 2.0f; 
    [Tooltip("Seberapa cepat berhenti saat lepas gas (Semakin kecil = makin jauh meluncur)")]
    public float lajuPengereman = 1.0f; 

    [Header("--- Setting Handling ---")]
    public float cengkramanBan = 8f; 
    public float cengkramanDrift = 0.5f; 

    [Header("--- Setting Visual ---")]
    public float posisiTurunModel = 0.6f; 
    public float kecepatanMiring = 10f;

    [Header("--- Referensi ---")]
    public Rigidbody bolaFisika;
    public Transform modelSkuter;
    public Animator animator;
    
    // Variabel Internal
    private float targetGas;    // Input mentah dari keyboard (0, 1, atau -1)
    private float gasHalus;     // Input yang sudah dihaluskan (Naik turun perlahan)
    private float inputBelok;
    private bool isDrift;
    private bool diTanah;
    private float radiusBola = 0.5f; 
    private Vector3 normalJalan;
    private float jedaLompat = 0f;

    void Start()
    {
        bolaFisika.linearDamping = 1f; 
        bolaFisika.angularDamping = 10f; 
        modelSkuter.parent = null; 
        Debug.Log("Mode Smooth Acceleration Aktif!");
    }

    void Update()
    {
        // 1. INPUT RAW (Mentah)
        // Kita pakai GetAxisRaw supaya dapat angka bulat (0, 1, -1) instan
        // Nanti kita haluskan sendiri secara manual
        targetGas = Input.GetAxisRaw("Vertical"); 
        inputBelok = Input.GetAxis("Horizontal");

        // --- LOGIKA AKSELERASI (Updated) ---
        // Jika pemain menekan tombol (targetGas tidak 0), gunakan laju Akselerasi
        // Jika pemain melepas tombol (targetGas 0), gunakan laju Pengereman
        float lajuPerubahan = (targetGas != 0) ? lajuAkselerasi : lajuPengereman;

        // Gerakkan nilai 'gasHalus' menuju 'targetGas' secara bertahap
        gasHalus = Mathf.MoveTowards(gasHalus, targetGas, lajuPerubahan * Time.deltaTime);


        // 2. INPUT DRIFT & LOMPAT
        isDrift = Input.GetKey(KeyCode.LeftShift);

        if (Input.GetKeyDown(KeyCode.Space) && diTanah)
        {
            LakukanLompat();
        }

        // 3. VISUAL & ANIMASI
        UpdateVisual();
        UpdateAnimasi();

        if (jedaLompat > 0) jedaLompat -= Time.deltaTime;
    }

    void LakukanLompat()
    {
        Vector3 vel = bolaFisika.linearVelocity;
        vel.y = 0;
        bolaFisika.linearVelocity = vel;
        bolaFisika.AddForce(Vector3.up * kekuatanLompat, ForceMode.VelocityChange);
        
        jedaLompat = 0.2f; 
        diTanah = false;
        if(animator != null) animator.SetTrigger("Jump");
    }

    void FixedUpdate()
    {
        if (bolaFisika == null) return;

        // 1. CEK TANAH
        if (jedaLompat > 0) 
        {
            diTanah = false;
        }
        else 
        {
            RaycastHit hit;
            diTanah = Physics.Raycast(bolaFisika.position, Vector3.down, out hit, radiusBola + 0.6f);
            normalJalan = diTanah ? hit.normal : Vector3.up;
        }

        // 2. FISIKA
        if (diTanah)
        {
            // --- MAJU MENGGUNAKAN 'gasHalus' (Bukan targetGas) ---
            Vector3 arahMajuMiring = Vector3.ProjectOnPlane(modelSkuter.forward, normalJalan).normalized;
            bolaFisika.AddForce(arahMajuMiring * gasHalus * kecepatan, ForceMode.Acceleration);

            // Grip Samping
            Vector3 kecepatanLokal = modelSkuter.InverseTransformDirection(bolaFisika.linearVelocity);
            float gripSaatIni = isDrift ? cengkramanDrift : cengkramanBan;
            Vector3 gayaGrip = modelSkuter.right * -kecepatanLokal.x * gripSaatIni;
            bolaFisika.AddForce(gayaGrip, ForceMode.Acceleration);

            // Downforce
            bolaFisika.AddForce(-normalJalan * downForce, ForceMode.Acceleration);
        }
        else
        {
            bolaFisika.AddForce(Vector3.down * 20f, ForceMode.Acceleration);
            
            // Air Control
            if (targetGas != 0)
                bolaFisika.AddForce(modelSkuter.forward * targetGas * (kecepatan * 0.3f), ForceMode.Acceleration);
        }
    }

    void UpdateVisual()
    {
        if (modelSkuter == null || bolaFisika == null) return;

        // Posisi
        Vector3 posisiBaru = bolaFisika.position;
        posisiBaru.y -= posisiTurunModel;
        modelSkuter.position = posisiBaru;

        // Rotasi Belok
        float rotasiY = modelSkuter.eulerAngles.y;
        float kecepatanMotor = bolaFisika.linearVelocity.magnitude;
        
        // Kita pakai gasHalus untuk syarat belok, supaya pas meluncur pelan (lepas gas) masih bisa belok
        if (Mathf.Abs(gasHalus) > 0.1f || kecepatanMotor > 1f || !diTanah) 
        {
            float putaran = inputBelok * kecepatanPutar * Time.deltaTime;
            
            // Logika Mundur: Cek gasHalus, kalau negatif berarti sedang mundur
            if (gasHalus < -0.1f && diTanah && !isDrift) putaran *= -1; 
            
            rotasiY += putaran;
        }

        Quaternion targetRotation = Quaternion.Euler(0, rotasiY, 0);
        if (diTanah)
        {
            Vector3 projForward = Vector3.ProjectOnPlane(modelSkuter.forward, normalJalan);
            Quaternion slopeRot = Quaternion.LookRotation(projForward, normalJalan);
            targetRotation = Quaternion.Euler(slopeRot.eulerAngles.x, rotasiY, 0);
        }
        
        modelSkuter.rotation = Quaternion.Lerp(modelSkuter.rotation, targetRotation, kecepatanMiring * Time.deltaTime);
    }

    void UpdateAnimasi()
    {
        if (animator != null)
        {
            animator.SetFloat("Turn", inputBelok); 
            animator.SetBool("IsDrifting", isDrift);
            // Gunakan gasHalus agar animasi roda berputar melambat perlahan
            animator.SetFloat("Speed", Mathf.Abs(gasHalus)); 
        }
    }

    // --- FITUR BARU: SISTEM BOOST ---
    
    // Variabel untuk menyimpan kecepatan asli
    private float kecepatanNormal;
    private bool sedangBoost = false;

    // Fungsi ini akan dipanggil oleh Kotak Item
    public void AktifkanBoost(float pelipatGanda, float durasi)
    {
        if (!sedangBoost)
        {
            kecepatanNormal = kecepatan; // Simpan kecepatan asli (misal 60)
            sedangBoost = true;
        }

        // Hentikan boost lama jika ada, biar timer di-reset
        StopCoroutine("ProsesBoost"); 
        StartCoroutine(ProsesBoost(pelipatGanda, durasi));
    }

    System.Collections.IEnumerator ProsesBoost(float multiplier, float durasi)
    {
        // 1. Naikkan Kecepatan
        kecepatan = kecepatanNormal * multiplier;
        Debug.Log("BOOST AKTIF! Kecepatan: " + kecepatan);

        // (Opsional) Efek visual, misal FOV kamera melebar atau partikel api
        // ...

        // 2. Tunggu sekian detik
        yield return new WaitForSeconds(durasi);

        // 3. Kembalikan ke Normal
        kecepatan = kecepatanNormal;
        sedangBoost = false;
        Debug.Log("Boost Selesai. Kembali normal.");
    }

        public void KenaSerangan()
    {
        Debug.Log("Aduh! Kena serangan!");
        
        // CONTOH EFEK:
        // 1. Mengurangi kecepatan drastis
        this.kecepatan = 0; 
        
        // 2. Membuat skuter terpental sedikit ke atas
        if (bolaFisika != null) // Mengacu pada Rigidbody bolaFisika di YAML kamu
        {
            bolaFisika.AddExplosionForce(500f, transform.position, 3f);
        }

        // Opsional: Tambahkan logika Coroutine untuk mengembalikan kecepatan normal setelah 2 detik
        StartCoroutine(PulihkanKondisi());
    }

    System.Collections.IEnumerator PulihkanKondisi()
    {
        yield return new WaitForSeconds(2f);
        this.kecepatan = 50; // Kembalikan ke nilai default (sesuai settingan di Inspector)
    }
}