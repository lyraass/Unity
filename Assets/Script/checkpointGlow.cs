using UnityEngine;
using System.Collections;

public class CheckpointGlow : MonoBehaviour
{
    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        Color c = sr.color;
        c.a = 0; // mulai transparan
        sr.color = c;
        gameObject.SetActive(false);
    }

    public void PlayGlow()
    {
        gameObject.SetActive(true);
        StartCoroutine(FadeGlow());
    }

    IEnumerator FadeGlow()
    {
        // Fade in
        for (float t = 0; t < 1; t += Time.deltaTime)
        {
            Color c = sr.color;
            c.a = Mathf.Lerp(0, 1, t);
            sr.color = c;
            yield return null;
        }

        // Tunggu sedikit saat menyala penuh
        yield return new WaitForSeconds(0.3f);

        // Fade out
        for (float t = 0; t < 1; t += Time.deltaTime)
        {
            Color c = sr.color;
            c.a = Mathf.Lerp(1, 0, t);
            sr.color = c;
            yield return null;
        }

        gameObject.SetActive(false);
    }
}
