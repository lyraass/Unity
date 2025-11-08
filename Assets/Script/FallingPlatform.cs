using System.Collections;
using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    public float fallDelay = 0.5f;     // Waktu tunda sebelum jatuh
    public float resetDelay = 2f;      // Waktu sebelum platform kembali ke posisi awal
    public float returnDelay = 1f;     // Waktu untuk menunggu sebelum platform aktif lagi

    private Rigidbody2D rb;
    private Vector3 initialPosition;   // Posisi awal platform
    private Quaternion initialRotation; // Rotasi awal platform
    private bool isFalling = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;
        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player") && !isFalling)
        {
            StartCoroutine(FallAndReset());
        }
    }

    IEnumerator FallAndReset()
    {
        isFalling = true;

        // Tunggu sedikit sebelum jatuh
        yield return new WaitForSeconds(fallDelay);
        rb.bodyType = RigidbodyType2D.Dynamic;

        // Tunggu sampai waktu reset
        yield return new WaitForSeconds(resetDelay);

        // Matikan physics sementara agar bisa di-reset
        rb.bodyType = RigidbodyType2D.Static;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        // Balik ke posisi & rotasi awal
        transform.position = initialPosition;
        transform.rotation = initialRotation;

        // Tunggu sebentar sebelum bisa dipakai lagi
        yield return new WaitForSeconds(returnDelay);

        isFalling = false;
    }
}
