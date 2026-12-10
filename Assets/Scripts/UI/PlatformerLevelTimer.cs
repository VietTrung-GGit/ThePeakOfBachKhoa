
using System;
using UnityEngine;

public class PlatformerLevelTimer : MonoBehaviour
{
    public static PlatformerLevelTimer Instance { get; private set; }

    [Header("Timer Configuration")]
    [SerializeField, Min(1f)]
    private float initialDurationSeconds = 180f;

    [SerializeField]
    private bool startOnSceneLoad = true;

    public float RemainingSeconds { get; private set; }
    public float TotalSeconds { get; private set; }

    public float ElapsedSeconds =>
        TotalSeconds - RemainingSeconds;

    public string CurrentLevelId { get; private set; }

    public bool IsRunning { get; private set; }
    public bool IsTimeUp { get; private set; }

    public event Action<float, float> OnTimerChanged;
    public event Action OnTimeExpired;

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
        if (startOnSceneLoad)
        {
            StartTimer(initialDurationSeconds);
        }
    }

    private void Update()
    {
        if (!IsRunning || IsTimeUp)
            return;

        RemainingSeconds -= Time.deltaTime;

        if (RemainingSeconds <= 0f)
        {
            RemainingSeconds = 0f;
            IsRunning = false;
            IsTimeUp = true;

            NotifyTimerChanged();

            Debug.LogWarning("TIME UP!");

            OnTimeExpired?.Invoke();
            return;
        }

        NotifyTimerChanged();
    }

    // Start timer using the duration configured in Inspector.
    public void StartTimer()
    {
        StartTimer(initialDurationSeconds);
    }

    // Start or reset timer using a specific duration.
    public void StartTimer(float durationSeconds)
    {
        if (durationSeconds <= 0f)
        {
            Debug.LogError("Timer duration must be greater than zero!");
            return;
        }

        TotalSeconds = durationSeconds;
        RemainingSeconds = durationSeconds;

        CurrentLevelId = string.Empty;

        IsTimeUp = false;
        IsRunning = true;

        NotifyTimerChanged();

        Debug.Log($"Timer started: {durationSeconds} seconds");
    }

    // Optional label for identifying the current level in logs.
    public void StartTimer(float durationSeconds, string levelId)
    {
        StartTimer(durationSeconds);
        CurrentLevelId = levelId;
    }

    public void PauseTimer()
    {
        IsRunning = false;
    }

    public void ResumeTimer()
    {
        if (!IsTimeUp && RemainingSeconds > 0f)
            IsRunning = true;
    }

    public void StopTimer()
    {
        IsRunning = false;
    }

    private void NotifyTimerChanged()
    {
        OnTimerChanged?.Invoke(
            RemainingSeconds,
            TotalSeconds
        );
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
