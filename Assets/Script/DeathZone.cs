using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerRespawn respawn = other.GetComponent<PlayerRespawn>();

            if (respawn != null)
            {
                // Cek apakah player sudah punya checkpoint
                if (respawn.HasCheckpoint())
                {
                    // Kalau sudah, respawn
                    respawn.Respawn();
                }
                else
                {
                    // Kalau belum, game over (lose)
                    Debug.Log("Player belum punya checkpoint! Game Over!");
                    // Misalnya kamu punya GameManager
                    // GameManager.Instance.GameOver();

                    // Untuk sekarang bisa pakai:
                    Time.timeScale = 0; // pause game sementara
                }
            }
        }
    }
}
