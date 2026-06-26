using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject instructionsPanel;

    [Header("Instruction Pages (ordered)")]
    public GameObject[] instructionPages;

    private int currentPageIndex = 0;

    private void Start()
    {
        Time.timeScale = 0f;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        ShowMainMenu();
    }

    // ===================== MAIN MENU =====================

    public void PlayGame()
    {
        // TODO: play click sound
        SceneManager.LoadScene(1); // first level build index
    }

    public void OpenInstructions()
    {
        // TODO: play click sound
        mainMenuPanel.SetActive(false);
        instructionsPanel.SetActive(true);
        ShowInstructionPage(0);
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        instructionsPanel.SetActive(false);
    }

    public void ExitGame()
    {
        // TODO: play click sound

#if UNITY_EDITOR
        // Stop play mode in the editor
        UnityEditor.EditorApplication.isPlaying = false;
#else
    // Quit the built application
    Application.Quit();
#endif
    }


    // ===================== INSTRUCTIONS =====================

    public void BackFromInstructions()
    {
        // TODO: play click sound
        ShowMainMenu();
    }

    public void NextPage()
    {
        // TODO: play click sound
        if (currentPageIndex < instructionPages.Length - 1)
            ShowInstructionPage(currentPageIndex + 1);
    }

    public void PreviousPage()
    {
        // TODO: play click sound
        if (currentPageIndex > 0)
            ShowInstructionPage(currentPageIndex - 1);
    }

    private void ShowInstructionPage(int index)
    {
        currentPageIndex = index;

        for (int i = 0; i < instructionPages.Length; i++)
            instructionPages[i].SetActive(i == currentPageIndex);
    }
}