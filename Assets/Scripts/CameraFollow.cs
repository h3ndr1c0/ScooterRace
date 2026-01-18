using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target; // Masukkan 'ModelSkuter' ke sini

    [Header("Pengaturan Posisi")]
    public float jarakBelakang = 6.0f; // Seberapa jauh di belakang motor
    public float ketinggian = 3.0f;    // Seberapa tinggi dari tanah
    public float kecepatanGerak = 5.0f; // Semakin kecil = semakin "malas" (smooth)
    public float kecepatanPutar = 10.0f; // Kecepatan kamera berputar ikut belok

    void LateUpdate()
    {
        if (target == null) return;

        // --- 1. MENGATUR POSISI (FOLLOW) ---
        // Hitung posisi tujuan: Di belakang target + Di atas target
        // Kita pakai arah 'target.forward' (depan) dan 'target.up' (atas)
        Vector3 posisiTujuan = target.position - (target.forward * jarakBelakang) + (Vector3.up * ketinggian);

        // Pindahkan kamera pelan-pelan (Lerp) dari posisi sekarang ke posisi tujuan
        Vector3 posisiHalus = Vector3.Lerp(transform.position, posisiTujuan, kecepatanGerak * Time.deltaTime);
        transform.position = posisiHalus;


        // --- 2. MENGATUR ARAH PANDANG (LOOK AT) ---
        // Agar kamera selalu melihat ke punggung pemain
        // Kita pakai Lerp juga untuk rotasinya biar tidak pusing saat motor belok tajam
        Vector3 arahPandang = target.position - transform.position;
        arahPandang.y = 0; // Kunci sumbu Y agar kamera tidak dongak ke atas/bawah berlebihan

        if (arahPandang != Vector3.zero)
        {
            Quaternion rotasiTujuan = Quaternion.LookRotation(arahPandang);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotasiTujuan, kecepatanPutar * Time.deltaTime);
        }
        
        // Sedikit menunduk ke bawah agar jalanan kelihatan
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}