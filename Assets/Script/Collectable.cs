using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectable : MonoBehaviour
{
    // Jenis collectible: bisa Coin atau Health
    public enum CollectableType { Coin, Health }
    public CollectableType type = CollectableType.Coin;

    // Nilai koin atau jumlah darah yang ditambah
    public int collectableValue = 1;

    // Audio opsional untuk collectible
    public AudioClip pickupSFX;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            switch (type)
            {
                case CollectableType.Coin:
                    // Tambah koin ke CollectableManager
                    CollectableManager.Instance.AddCoin(collectableValue);
                    break;

                case CollectableType.Health:
                    // Tambah darah ke player
                    PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
                    if (playerHealth != null)
                    {
                        playerHealth.AddHealth(collectableValue);
                    }
                    break;
            }

            // Mainkan suara pickup melalui AudioSource CollectableManager
            if (pickupSFX != null && CollectableManager.Instance != null)
            {
                AudioSource managerAudio = CollectableManager.Instance.GetComponent<AudioSource>();
                if (managerAudio != null)
                {
                    managerAudio.PlayOneShot(pickupSFX);
                }
            }

            // Hapus collectible setelah diambil
            Destroy(transform.parent != null ? transform.parent.gameObject : gameObject);
        }
    }
}
