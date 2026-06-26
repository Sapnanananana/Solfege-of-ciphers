using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalDoor : MonoBehaviour
{
    public GameObject winPanel;

    private bool playerInside = false;

    private void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        playerInside = true;
        TryFinishIfReady();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        playerInside = false;
    }

    private void TryFinishIfReady()
    {
        if (!playerInside) return;
        if (KeyManager.Instance == null) return;

        if (KeyManager.Instance.HasAllKeys)
        {
            FinishLevel();
        }
    }

    private void FinishLevel()
    {
        // Enable win panel
        if (winPanel != null) winPanel.SetActive(true);

        Time.timeScale = 0f;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        // TODO: play level-complete sound, VFX, save stats, load next scene, etc.

        // Optional: freeze gameplay
        // Time.timeScale = 0f;
    }

    public void NextLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        // Check if nextIndex exists in build settings
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }
}