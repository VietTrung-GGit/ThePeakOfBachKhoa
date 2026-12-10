
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlatformerHUD : MonoBehaviour
{
    public static PlatformerHUD Instance { get; private set; }

    [Header("Timer")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Image timerFill;

    [Header("Score")]
    [SerializeField] private TMP_Text scoreText;

    [Header("Collectibles")]
    [SerializeField] private TMP_Text creditOrbText;
    [SerializeField] private TMP_Text featherText;
    [Header("Grade UI")]
    [SerializeField] private Image gradeIcon;
    [SerializeField] private TMP_Text gradeText;

    [SerializeField] private Sprite gradeDSprite;
    [SerializeField] private Sprite gradeCSprite;
    [SerializeField] private Sprite gradeBSprite;
    [SerializeField] private Sprite gradeASprite;
    [SerializeField] private Sprite gradeAPlusSprite;
    [SerializeField] private Sprite gradeSVBKSprite;
    private ScoreManager scoreManager;
    private PlatformerLevelTimer levelTimer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        scoreManager = ScoreManager.Instance;
        levelTimer = PlatformerLevelTimer.Instance;

        if (scoreManager != null)
        {
            scoreManager.OnScoreChanged += UpdateScoreUI;
            UpdateScoreUI();
        }
        else
        {
            Debug.LogError("PlatformerHUD: ScoreManager missing!");
        }

        if (levelTimer != null)
        {
            levelTimer.OnTimerChanged += UpdateTimerUI;

            UpdateTimerUI(
                levelTimer.RemainingSeconds,
                levelTimer.TotalSeconds
            );
        }
        else
        {
            Debug.LogError("PlatformerHUD: Timer missing!");
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreManager == null) return;

        if (scoreText != null)
        {
            scoreText.text =
                scoreManager.CurrentScore.ToString("N0");
        }

        if (gradeText != null)
        {
            UpdateGradeUI(scoreManager.CurrentGrade);
        }

        if (creditOrbText != null)
        {
            creditOrbText.text =
                $"{scoreManager.CreditOrbCount}/5";
        }

        if (featherText != null)
        {
            featherText.text =
                $"{scoreManager.CommunityFeatherCount}/3";
        }
    }
   
    private void UpdateGradeUI(string grade)
    {
        Sprite selectedSprite = grade switch
        {
            "D" => gradeDSprite,
            "C" => gradeCSprite,
            "B" => gradeBSprite,
            "A" => gradeASprite,
            "A+" => gradeAPlusSprite,
            "SVBK" => gradeSVBKSprite,
            _ => null
        };

        bool hasSprite = selectedSprite != null;

        // Display rank artwork without replacing the background badge.
        if (gradeIcon != null)
        {
            gradeIcon.sprite = selectedSprite;
            gradeIcon.enabled = hasSprite;
        }

        // Fallback for grades without an assigned sprite, such as F.
        if (gradeText != null)
        {
            gradeText.gameObject.SetActive(!hasSprite);

            if (!hasSprite)
                gradeText.text = grade;
        }
    }


    private void UpdateTimerUI(float remaining, float total)
    {
        int seconds = Mathf.CeilToInt(remaining);

        int minutes = seconds / 60;
        int remainder = seconds % 60;

        if (timerText != null)
        {
            timerText.text =
                $"{minutes:00}:{remainder:00}";

            timerText.color = remaining <= 10f
                ? Color.red
                : Color.white;
        }

        if (timerFill != null && total > 0f)
        {
            timerFill.fillAmount =
                Mathf.Clamp01(remaining / total);
        }
    }

    public void RefreshHUD()
    {
        UpdateScoreUI();

        if (levelTimer != null)
        {
            UpdateTimerUI(
                levelTimer.RemainingSeconds,
                levelTimer.TotalSeconds
            );
        }
    }

    public void SetHUDVisible(bool visible)
    {
        gameObject.SetActive(visible);
    }

    private void OnDestroy()
    {
        if (scoreManager != null)
        {
            scoreManager.OnScoreChanged -= UpdateScoreUI;
        }

        if (levelTimer != null)
        {
            levelTimer.OnTimerChanged -= UpdateTimerUI;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }
}
