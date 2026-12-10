
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class PlatformerGameOverController : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pauseButton;
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [Header("Result UI")]
    [SerializeField] private TMP_Text finalScoreText;
    [Header("Scene")]
    [SerializeField] private string mainMenuSceneName = "mainMenu";

    private PlatformerLevelTimer levelTimer;
    private bool gameOverShown;

    private void Awake()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    private void Start()
    {
        levelTimer = PlatformerLevelTimer.Instance;

        if (levelTimer == null)
        {
            Debug.LogError("GameOver: PlatformerLevelTimer not found!");
            return;
        }

        // Listen for timer expiration.
        levelTimer.OnTimeExpired += ShowGameOver;

        Debug.Log("GameOverController subscribed to OnTimeExpired.");

        if (levelTimer.IsTimeUp)
            ShowGameOver();
    }

    public void ShowGameOver()
    {
        if (gameOverShown) return;

        gameOverShown = true;
        if (ScoreManager.Instance != null) {
            int finalScore = ScoreManager.Instance.CurrentScore;

            if (finalScoreText != null)
            {
                finalScoreText.text = $"SCORE: {finalScore:N0}";
            }
            Debug.Log($"GAME OVER FINAL SCORE: {finalScore}");
        }
        Debug.Log("GAME OVER EVENT RECEIVED!");

        Time.timeScale = 0f;

        if (pauseButton != null)
            pauseButton.SetActive(false);

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            gameOverPanel.transform.SetAsLastSibling();
        }
        else
        {
            Debug.LogError("GameOverPanel reference is missing!");
        }
    }

    public void RetryStage()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnDestroy()
    {
        if (levelTimer != null)
            levelTimer.OnTimeExpired -= ShowGameOver;
    }
}
