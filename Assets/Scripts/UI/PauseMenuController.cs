
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Scene")]
    [SerializeField] private string mainMenuSceneName = "mainMenu";

    private bool isPaused = false;

    private void Awake()
    {
        Time.timeScale = 1f;

        // Keep PauseUI and PauseButton active.
        // Only hide the menu panels.
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    // Called by PauseButton.
    public void PauseGame()
    {
        if (isPaused) return;

        isPaused = true;

        Time.timeScale = 0f;

        if (PlatformerLevelTimer.Instance != null)
            PlatformerLevelTimer.Instance.PauseTimer();

        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
            pauseMenuPanel.transform.SetAsLastSibling();
        }
        else
        {
            Debug.LogError("PauseMenuPanel is not assigned!");
        }
    }

    // Called by ResumeButton.
    public void ResumeGame()
    {
        if (!isPaused) return;

        isPaused = false;

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        Time.timeScale = 1f;

        if (PlatformerLevelTimer.Instance != null)
            PlatformerLevelTimer.Instance.ResumeTimer();

        Debug.Log("Game Resumed");
    }

    // Called by SettingsButton.
    public void OpenSettings()
    {
        if (!isPaused)
            PauseGame();

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            settingsPanel.transform.SetAsLastSibling();
        }
        else
        {
            Debug.LogError("SettingsPanel is not assigned!");
        }
    }

    // Called by BackButton in Settings.
    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
            pauseMenuPanel.transform.SetAsLastSibling();
        }

        // The game remains paused.
        isPaused = true;
        Time.timeScale = 0f;
    }

    // Called by MainMenuButton or HomeButton.
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
