using UnityEngine;
using System.Collections.Generic;

public class EnemyAI : MonoBehaviour
{
    [Header("--- Setting Jalur ---")]
    public Transform waypointsParent; // Masukkan objek 'TrackWaypoints' kesini
    public float jarakGantiPoint = 5f; // Jarak toleransi untuk pindah ke titik berikutnya
    
    [Header("--- Setting Performa ---")]
    public float topSpeed = 60f;
    public float turnSpeed = 5f; // Kecepatan setir memutar
    public float downForce = 50f;
    
    [Header("--- Intelligent Behavior ---")]
    [Tooltip("Kurangi kecepatan jika sudut tikungan tajam")]
    public bool remDiTikungan = true;
    public float sudutTikunganTajam = 20f; // Jika sudut > 20 derajat, dia akan ngerem

    [Header("--- Referensi ---")]
    public Rigidbody bolaFisika;
    public Transform modelSkuter;
    public Animator animator;

    // Internal Variables
    private List<Transform> nodes = new List<Transform>();
    private int currentIndex = 0;
    private float inputGasAI;
    private float inputBelokAI;
    private bool diTanah;
    private Vector3 normalJalan;

    void Start()
    {
        // 1. Ambil semua anak dari WaypointsParent
        Transform[] transforms = waypointsParent.GetComponentsInChildren<Transform>();
        foreach(Transform t in transforms)
        {
            if(t != waypointsParent) // Jangan masukkan bapaknya, cuma anaknya
            {
                nodes.Add(t);
            }
        }
        
        Debug.Log("AI Siap! Jumlah Waypoint: " + nodes.Count);

        // Setup Fisika Bola
        bolaFisika.linearDamping = 1f;
        bolaFisika.angularDamping = 10f;
        modelSkuter.parent = null; // Lepas visual dari bola
    }

    void FixedUpdate()
    {
        if(nodes.Count == 0) return;

        Drive();
        CheckWaypointDistance();
        HandlePhysics();
        UpdateVisual();
    }

    void Drive()
    {
        // 1. Cari posisi target saat ini
        Vector3 targetPos = nodes[currentIndex].position;
        
        // 2. Hitung arah ke target
        Vector3 arahKeTarget = targetPos - modelSkuter.position;
        arahKeTarget.y = 0; // Abaikan tinggi, kita cuma butuh kiri/kanan

        // 3. Menghitung Setir (Steering)
        // Menggunakan SignedAngle untuk tahu target ada di kiri (-) atau kanan (+)
        float sudutBelok = Vector3.SignedAngle(modelSkuter.forward, arahKeTarget, Vector3.up);
        
        // Normalisasi sudut menjadi -1 (Kiri) sampai 1 (Kanan)
        inputBelokAI = Mathf.Clamp(sudutBelok / 45f, -1f, 1f);

        // 4. Logika Gas & Rem (Improved Behavior)
        if (remDiTikungan && Mathf.Abs(sudutBelok) > sudutTikunganTajam)
        {
            // Jika tikungan tajam, kurangi gas (ngerem dikit)
            inputGasAI = 0.5f; 
        }
        else
        {
            // Jalan lurus / tikungan landai = Gas Pol
            inputGasAI = 1f;
        }
    }

    void CheckWaypointDistance()
    {
        // Cek jarak musuh ke waypoint target
        float dist = Vector3.Distance(modelSkuter.position, nodes[currentIndex].position);

        if(dist < jarakGantiPoint)
        {
            // Pindah ke waypoint selanjutnya
            currentIndex++;
            
            // Jika sudah habis (finish), ulang ke 0 (Looping track)
            if(currentIndex >= nodes.Count)
            {
                currentIndex = 0;
            }
        }
    }

    void HandlePhysics()
    {
        // Copy logika fisika dari Player Controller agar seimbang
        RaycastHit hit;
        diTanah = Physics.Raycast(bolaFisika.position, Vector3.down, out hit, 1.1f);

        if (diTanah)
        {
            normalJalan = hit.normal;
            
            // Maju
            Vector3 arahMaju = Vector3.ProjectOnPlane(modelSkuter.forward, normalJalan).normalized;
            bolaFisika.AddForce(arahMaju * inputGasAI * topSpeed, ForceMode.Acceleration);

            // Grip (Anti-Slide Samping)
            Vector3 localVel = modelSkuter.InverseTransformDirection(bolaFisika.linearVelocity);
            bolaFisika.AddForce(modelSkuter.right * -localVel.x * 10f, ForceMode.Acceleration); // Grip musuh dibuat kuat biar stabil

            // Downforce
            bolaFisika.AddForce(-normalJalan * downForce, ForceMode.Acceleration);
        }
        else
        {
            // Gravitasi ekstra
            bolaFisika.AddForce(Vector3.down * 20f, ForceMode.Acceleration);
            normalJalan = Vector3.up;
        }
    }

    void UpdateVisual()
    {
        // Sinkronisasi posisi bola & model
        Vector3 pos = bolaFisika.position;
        pos.y -= 0.6f; // Sesuaikan tinggi model
        modelSkuter.position = pos;

        // Rotasi Halus (Smooth Look At)
        // Musuh melihat ke arah waypoint selanjutnya, tapi pelan-pelan (Slerp)
        Vector3 targetDir = nodes[currentIndex].position - modelSkuter.position;
        targetDir.y = 0;
        if(targetDir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(targetDir);
            
            // Kita gabungkan dengan kemiringan jalan
            if(diTanah)
            {
                Quaternion slopeRot = Quaternion.FromToRotation(Vector3.up, normalJalan);
                targetRot = slopeRot * targetRot;
            }

            modelSkuter.rotation = Quaternion.Slerp(modelSkuter.rotation, targetRot, turnSpeed * Time.deltaTime);
        }

        // Animasi
        if(animator != null)
        {
            animator.SetFloat("Turn", inputBelokAI);
            animator.SetFloat("Speed", inputGasAI);
            // Musuh jarang drift, jadi kita set false dulu
            animator.SetBool("IsDrifting", false);
        }
    }
}