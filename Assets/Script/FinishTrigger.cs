using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    // Masukkan script manager ke sini lewat Inspector
    public TimeTrialManager gameManager; 

    void OnTriggerEnter(Collider other)
    {
        // Cek apakah yang nabrak adalah Player (Pastikan Player punya tag "Player" atau cek nama root)
        // Kita cek root-nya karena collider ada di bola, tapi script mungkin di parent
        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            gameManager.PlayerFinish();
        }
    }
}