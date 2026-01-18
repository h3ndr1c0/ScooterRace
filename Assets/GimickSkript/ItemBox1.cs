using UnityEngine;

public class ItemBox1 : MonoBehaviour
{
    public GameObject itemRewardPrefab; // Prefab ProjectileItem dimasukkan di sini
    public float respawnTime = 3f;
    private Renderer visuals;
    private Collider col;

    void Start()
    {
        visuals = GetComponent<Renderer>();
        col = GetComponent<Collider>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            KartItemSystem itemSystem = other.GetComponent<KartItemSystem>();
            if (itemSystem != null && !itemSystem.hasItem)
            {
                itemSystem.PickupItem(itemRewardPrefab);
                StartCoroutine(RespawnRoutine());
            }
        }
    }

    // Menghilangkan kotak sementara lalu memunculkannya lagi
    System.Collections.IEnumerator RespawnRoutine()
    {
        visuals.enabled = false;
        col.enabled = false;
        yield return new WaitForSeconds(respawnTime);
        visuals.enabled = true;
        col.enabled = true;
    }
}