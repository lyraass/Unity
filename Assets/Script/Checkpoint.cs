using System.Collections;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Efek Glow (Sprite yang Menyala)")]
    public GameObject glowEffect; // drag sprite glow di sini

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Simpan posisi checkpoint ke PlayerRespawn (kalau ada)
            PlayerRespawn respawn = other.GetComponent<PlayerRespawn>();
            if (respawn != null)
            {
                respawn.SetCheckpoint(transform.position);
            }

            // Aktifkan efek glow
            if (glowEffect != null)
            {
                StartCoroutine(ShowGlow());
            }
        }
    }

    private IEnumerator ShowGlow()
    {
        glowEffect.SetActive(true);

        // Ambil SpriteRenderer dari efek glow
        SpriteRenderer sr = glowEffect.GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            // Fade in
            for (float t = 0; t < 1; t += Time.deltaTime * 2)
            {
                Color c = sr.color;
                c.a = Mathf.Lerp(0, 1, t);
                sr.color = c;
                yield return null;
            }

            // Tunggu sebentar saat menyala penuh
            yield return new WaitForSeconds(0.3f);

            // Fade out
            for (float t = 0; t < 1; t += Time.deltaTime * 2)
            {
                Color c = sr.color;
                c.a = Mathf.Lerp(1, 0, t);
                sr.color = c;
                yield return null;
            }
        }

        glowEffect.SetActive(false);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
    }
}
