using UnityEngine;

public class KartItemSystem : MonoBehaviour
{
    [Header("Settings")]
    public Transform firePoint; // Masukkan ItemSpawnPoint di sini
    public KeyCode useItemKey = KeyCode.Space; // Tombol untuk lempar

    [Header("Inventory")]
    public GameObject currentItemPrefab; // Item yang sedang dibawa
    public bool hasItem = false;

    void Update()
    {
        // Jika punya item dan tombol ditekan
        if (hasItem && Input.GetKeyDown(useItemKey))
        {
            UseItem();
        }
    }

    // Fungsi untuk mengambil item (dipanggil saat menabrak kotak item)
    public void PickupItem(GameObject itemPrefab)
    {
        if (!hasItem)
        {
            currentItemPrefab = itemPrefab;
            hasItem = true;
            Debug.Log("Dapat Item!");
            // Di sini bisa tambahkan kode untuk menampilkan UI ikon item
        }
    }

    void UseItem()
    {
        if (currentItemPrefab != null && firePoint != null)
        {
            // Spawn item
            GameObject projectile = Instantiate(currentItemPrefab, firePoint.position, firePoint.rotation);
            
            // Beri tahu projectile siapa yang menembaknya (agar tidak kena diri sendiri)
            ProjectileLogic logic = projectile.GetComponent<ProjectileLogic>();
            if (logic != null)
            {
                logic.owner = this.gameObject;
            }

            // Reset inventory
            hasItem = false;
            currentItemPrefab = null;
            Debug.Log("Item Dilempar!");
        }
    }
}