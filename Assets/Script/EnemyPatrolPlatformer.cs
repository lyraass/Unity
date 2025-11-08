using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrolPlatformer : MonoBehaviour
{
    public Transform PointTujuan1, PointTujuan2;
    public float speed;

    private Rigidbody2D rb;
    private Transform target;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        target = PointTujuan1;
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        float direction = Mathf.Sign(target.position.x - transform.position.x);
        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);

        // Update parameter animator
        float currentSpeed = Mathf.Abs(rb.linearVelocity.x);
        animator.SetBool("IsRunning", currentSpeed > 0.1f);

        if (Vector2.Distance(transform.position, target.position) < 0.5f)
        {
            target = (target == PointTujuan1) ? PointTujuan2 : PointTujuan1;
            Flip();
        }
    }

    void Flip()
    {
        spriteRenderer.flipX = !spriteRenderer.flipX;
    }
}
