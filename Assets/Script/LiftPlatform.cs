using UnityEngine;

public class LiftPlatform : MonoBehaviour
{
    public Transform topPosition;       // Posisi atas tujuan lift
    public float speed = 2f;            // Kecepatan naik lift
    private bool hasActivated = false;  // Apakah lift sudah naik

    void Update()
    {
        if (hasActivated)
        {
            // Gerakkan platform ke posisi atas
            transform.position = Vector3.MoveTowards(transform.position, topPosition.position, speed * Time.deltaTime);

            // Jika sudah sampai atas, hentikan gerakan
            if (Vector3.Distance(transform.position, topPosition.position) < 0.01f)
            {
                enabled = false; // Nonaktifkan skrip setelah selesai
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!hasActivated && collision.CompareTag("Player"))
        {
            hasActivated = true;
        }
    }
}
