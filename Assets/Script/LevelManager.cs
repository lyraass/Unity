using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // ⬅️ Tambahkan ini untuk ganti scene

public class LevelManager : MonoBehaviour
{
    public GameObject victoryPanel;
    public int targetCoins;
    public AudioClip vicotrySFX;

    private AudioSource audioSource;
    private bool hasWon = false; // ⬅️ biar Victory cuma dijalankan sekali

    void Start()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (!hasWon && CollectableManager.Instance != null && 
            CollectableManager.Instance.GetCoinCount() >= targetCoins)
        {
            ShowVictoryPanel();
        }
    }

    void ShowVictoryPanel()
    {
        hasWon = true; // ⬅️ tandai sudah menang

        // Mainkan SFX Victory
        if (vicotrySFX != null && audioSource != null)
            audioSource.PlayOneShot(vicotrySFX);

        // Kalau kamu masih mau panel muncul sebentar, aktifkan ini:
        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        // Delay 1.5 detik biar SFX sempat diputar sebelum pindah scene
        Invoke("LoadNextScene", 0.1f);
    }

    void LoadNextScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "Level 1")
        {
            SceneManager.LoadScene("Level 2");
        }
        else if (currentScene == "Level 2")
        {
            SceneManager.LoadScene("Credit Scene");
        }

        // Kembalikan time scale (kalau kamu hentikan waktu sebelumnya)
        Time.timeScale = 1;
    }
}
