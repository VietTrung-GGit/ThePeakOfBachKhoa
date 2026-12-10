
using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Scoring")]
    [SerializeField, Min(0)]
    private int scorePenaltyPerHit = 100;

    public int CurrentScore { get; private set; }
    public int CreditOrbCount { get; private set; }
    public int CommunityFeatherCount { get; private set; }
    public int HitCount { get; private set; }

    public event Action OnScoreChanged;

    public string CurrentGrade
    {
        get
        {
            if (CurrentScore > 8500)
            {
                return CommunityFeatherCount >= 3 ? "A+" : "A";
            }

            if (CurrentScore > 7000) return "B";
            if (CurrentScore > 5500) return "C";
            if (CurrentScore > 4000) return "D";

            return "F";
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void AddScore(int amount)
    {
        if (amount <= 0) return;

        ChangeScore(amount);
    }

    public void SubtractScore(int amount)
    {
        if (amount <= 0) return;

        ChangeScore(-amount);
    }

    private void ChangeScore(int amount)
    {
        CurrentScore = Mathf.Max(0, CurrentScore + amount);

        OnScoreChanged?.Invoke();

        Debug.Log($"Score: {CurrentScore}");
    }

    public void RegisterCollectible(
        CollectibleType type,
        int points)
    {
        switch (type)
        {
            case CollectibleType.CreditOrb:
                CreditOrbCount++;
                break;

            case CollectibleType.CommunityFeather:
                CommunityFeatherCount++;
                break;
        }

        AddScore(points);
    }

    public void RegisterPlayerHit()
    {
        HitCount++;

        SubtractScore(scorePenaltyPerHit);

        Debug.Log(
            $"Player hit! Hits: {HitCount}, " +
            $"Score penalty: {scorePenaltyPerHit}"
        );
    }

    public void RegisterEnemyDefeated()
    {
        AddScore(200);
    }

    public void ResetScore()
    {
        CurrentScore = 0;
        CreditOrbCount = 0;
        CommunityFeatherCount = 0;
        HitCount = 0;

        OnScoreChanged?.Invoke();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
