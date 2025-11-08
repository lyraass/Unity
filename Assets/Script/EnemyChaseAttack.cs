using System.Collections;
using UnityEngine;

public class EnemyChaseAttack : MonoBehaviour
{
    [Header("Patrol Points")]
    public Transform pointA;
    public Transform pointB;

    [Header("Movement Settings")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float detectionRange = 5f;
    public float chaseLimitRange = 8f;

    [Header("Attack Settings")]
    public float dashSpeed = 10f;
    public float dashCooldown = 2f;
    public int damage = 20;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;
    private Transform player;
    private Transform currentTarget;
    private Vector2 startPos;
    private float nextDashTime;

    private enum State { Patrol, Chase, Dash }
    private State state = State.Patrol;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        player = GameObject.FindGameObjectWithTag("Player").transform;
        currentTarget = pointA;
        startPos = transform.position;
    }

    void FixedUpdate()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        float distanceFromStart = Vector2.Distance(transform.position, startPos);

        // --- Ganti mode ---
        if (state != State.Dash)
        {
            if (distanceToPlayer <= detectionRange && distanceFromStart <= chaseLimitRange)
                state = State.Chase;
            else if (distanceFromStart > chaseLimitRange || distanceToPlayer > chaseLimitRange)
                state = State.Patrol;
        }

        // --- Jalankan perilaku sesuai mode ---
        switch (state)
        {
            case State.Patrol:
                Patrol();
                break;
            case State.Chase:
                Chase();
                if (distanceToPlayer < 2f && Time.time >= nextDashTime)
                    StartCoroutine(Dash());
                break;
        }
    }

    void Patrol()
    {
        MoveTo(currentTarget.position, patrolSpeed);

        if (Vector2.Distance(transform.position, currentTarget.position) < 0.3f)
            currentTarget = (currentTarget == pointA) ? pointB : pointA;
    }

    void Chase()
    {
        MoveTo(player.position, chaseSpeed);
    }

    void MoveTo(Vector2 targetPos, float speed)
    {
        Vector2 dir = (targetPos - (Vector2)transform.position).normalized;
        rb.linearVelocity = new Vector2(dir.x * speed, rb.linearVelocity.y);
        sr.flipX = dir.x < 0;
        anim.SetBool("IsRunning", true);
    }

    IEnumerator Dash()
    {
        state = State.Dash;
        nextDashTime = Time.time + dashCooldown;

        anim.SetTrigger("Dash");

        Vector2 dir = (player.position - transform.position).normalized;
        rb.linearVelocity = dir * dashSpeed;
        sr.flipX = dir.x < 0;

        yield return new WaitForSeconds(0.25f);

        rb.linearVelocity = Vector2.zero;
        state = State.Chase;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            PlayerHealth hp = col.GetComponent<PlayerHealth>();
            if (hp != null) hp.TakeDamage(damage);
        }
    }

    // --- Visualisasi area di editor ---
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Application.isPlaying ? (Vector3)startPos : transform.position, chaseLimitRange);
    }
}
