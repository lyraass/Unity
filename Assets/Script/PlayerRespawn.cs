using System.Collections;
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector2 lastCheckpointPos;
    private bool hasCheckpoint = false;

    [SerializeField] private float respawnHeightOffset = 2f;
    [SerializeField] private float invulnerabilityDuration = 3f;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool isInvulnerable = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        lastCheckpointPos = transform.position;
    }

    public void SetCheckpoint(Vector2 newCheckpoint)
    {
        lastCheckpointPos = newCheckpoint;
        hasCheckpoint = true;
        Debug.Log("Checkpoint tersimpan di: " + newCheckpoint);
    }

    public bool HasCheckpoint()
    {
        return hasCheckpoint;
    }

    public void Respawn()
    {
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0;
        transform.position = lastCheckpointPos + Vector2.up * respawnHeightOffset;

        if (animator != null)
            animator.SetTrigger("Respawn");

        StartCoroutine(EnableGravityAfterDelay(0.3f));
        StartCoroutine(InvulnerabilityBlinkCoroutine());
    }

    private IEnumerator EnableGravityAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        rb.gravityScale = 1;
    }

    // 🔥 Efek kedap-kedip (tanpa fade)
    private IEnumerator InvulnerabilityBlinkCoroutine()
    {
        isInvulnerable = true;
        float elapsed = 0f;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        while (elapsed < invulnerabilityDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        spriteRenderer.enabled = true;
        isInvulnerable = false;
        Debug.Log("Invulnerability selesai");
    }

    public bool IsInvulnerable()
    {
        return isInvulnerable;
    }

    // ✅ Dipanggil saat kena damage juga
    public void TriggerInvulnerability()
    {
        if (!isInvulnerable)
            StartCoroutine(InvulnerabilityBlinkCoroutine());
    }
}
