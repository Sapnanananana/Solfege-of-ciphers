using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI")]
    public GameObject pausePanel;

    [Header("Scene")]
    [Tooltip("Build index of Main Menu scene")]
    public int mainMenuSceneIndex = 0;

    private bool isPaused = false;

    private void Start()
    {
        ResumeGame(); // ensure clean state
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    // ===================== PAUSE / RESUME =====================

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // TODO: play pause open sound
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        // TODO: play pause close sound
    }

    // ===================== BUTTON CALLBACKS =====================

    public void OnYesExit()
    {
        Time.timeScale = 1f; // IMPORTANT: reset time
        // TODO: play confirm sound
        SceneManager.LoadScene(mainMenuSceneIndex);
    }

    public void OnNoStay()
    {
        // TODO: play cancel sound
        ResumeGame();
    }
}
