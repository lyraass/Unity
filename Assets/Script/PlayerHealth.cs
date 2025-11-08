using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    public Image healthBarFill;
    public GameObject panelLose;
    public AudioClip hitSFX;
    public AudioClip loseSFX;
    private AudioSource audioSource;

    private PlayerRespawn playerRespawn;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();

        audioSource = GetComponent<AudioSource>();
        playerRespawn = GetComponent<PlayerRespawn>();
    }

    public void TakeDamage(int damage)
    {
        // Jika kebal, abaikan damage
        if (playerRespawn != null && playerRespawn.IsInvulnerable())
        {
            Debug.Log("Player sedang kebal — damage diabaikan!");
            return;
        }

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthUI();

        if (hitSFX != null && audioSource != null)
            audioSource.PlayOneShot(hitSFX);

        // Aktifkan invulnerability kedip
        playerRespawn?.TriggerInvulnerability();

        if (currentHealth <= 0)
        {
            StartCoroutine(DieAndRespawn());
        }
    }

    public void AddHealth(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (healthBarFill != null)
        {
            float fillAmount = (float)currentHealth / maxHealth;
            healthBarFill.transform.localScale = new Vector3(fillAmount, 1, 1);
        }
    }

    public void TriggerLose()
    {
        if (playerRespawn != null && playerRespawn.HasCheckpoint())
        {
            Debug.Log("Player jatuh, tapi sudah punya checkpoint — respawn!");
            playerRespawn.Respawn();
        }
        else
        {
            Debug.Log("Player jatuh sebelum checkpoint — lose!");
            StartCoroutine(LoseGame());
        }
    }

    private IEnumerator DieAndRespawn()
    {
        Debug.Log("Player mati karena musuh, respawn...");
        if (playerRespawn != null)
        {
            playerRespawn.Respawn();
            yield break;
        }

        yield return LoseGame();
    }

    private IEnumerator LoseGame()
    {
        Debug.Log("Player kalah total!");

        if (panelLose != null)
            panelLose.SetActive(true);

        if (loseSFX != null && audioSource != null)
            audioSource.PlayOneShot(loseSFX);

        Time.timeScale = 0;
        yield return new WaitForSecondsRealtime(2f);
        gameObject.SetActive(false);
    }
}
