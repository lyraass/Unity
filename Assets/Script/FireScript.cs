using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireScript : MonoBehaviour
{
    public int damage = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }

            Destroy(gameObject); // peluru tetap dihancurkan setelah nabrak musuh
        }
        else if (!other.CompareTag("Player"))
        {
            Destroy(gameObject); // peluru hancur jika kena objek lain selain Player
        }
    }
}