using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float speed = 2f;
    public float detectionRange = 5f; // Jarak pendeteksian player
    public Transform player;
    public Animator anim;

    private bool isAttacking = false;

    void Update()
    {

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= detectionRange)
        {
            // Kalau player dekat → serang
            StartCoroutine(Attack());
        }
        else
        {
            // Jalan/lari ke arah player
            isAttacking = false;
            anim.SetBool("isAttacking", false);
            anim.SetBool("isRunning", true);

            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                speed * Time.deltaTime
            );

            // Balik arah sesuai posisi player
            if (player.position.x < transform.position.x)
                transform.localScale = new Vector3(-1, 1, 1);
            else
                transform.localScale = new Vector3(1, 1, 1);
        }
    }

    IEnumerator Attack()
    {
        if (!isAttacking)
        {
            isAttacking = true;
            anim.SetBool("isRunning", false);
            anim.SetBool("isAttacking", true);

            // Waktu animasi serangan
            yield return new WaitForSeconds(1f);

            anim.SetBool("isAttacking", false);
            isAttacking = false;
        }
    }
}
