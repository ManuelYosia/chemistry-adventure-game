using UnityEngine;
using System;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int BonusPoints { get; private set; }
    public int FinalScore { get; private set; }
    public int Stars { get; private set; }

    public event Action<int, int, int> OnResultCalculated; // Stars, Score, Bonus

    [Header("Settings")]
    [Tooltip("How many points (equivalent to seconds) each bonus point is worth.")]
    public int bonusMultiplier = 60; 

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.OnTaskCompleted += CalculateResult;
        }
    }

    private void OnDestroy()
    {
        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.OnTaskCompleted -= CalculateResult;
        }
    }

    /// <summary>
    /// Adds bonus points to the current session (e.g., from collecting items or solving side puzzles).
    /// </summary>
    public void AddBonusPoint(int points)
    {
        BonusPoints += points;
        Debug.Log("ScoreManager: Added " + points + " bonus points. Total: " + BonusPoints);
    }

    /// <summary>
    /// Calculates the final score and star rating based on remaining time and bonuses.
    /// Triggered automatically when TaskManager.OnTaskCompleted fires.
    /// </summary>
    public void CalculateResult()
    {
        if (TaskManager.Instance == null || TimerManager.Instance == null)
        {
            Debug.LogError("ScoreManager: Required managers (TaskManager or TimerManager) not found!");
            return;
        }

        LevelData levelData = TaskManager.Instance.CurrentLevelData;
        if (levelData == null)
        {
            Debug.LogError("ScoreManager: No LevelData found in TaskManager to base calculations on!");
            return;
        }

        // Stop the timer to lock the remaining time
        TimerManager.Instance.StopTimer();
        float remainingTime = TimerManager.Instance.RemainingTime;
        
        // FinalScore = RemainingTimeSeconds + (BonusPoints * Multiplier)
        FinalScore = Mathf.RoundToInt(remainingTime) + (BonusPoints * bonusMultiplier);

        // Max possible score used as baseline for star rating (300s by default)
        float baselineMaxScore = levelData.timeLimit;
        
        float performanceRatio = (float)FinalScore / baselineMaxScore;

        if (performanceRatio >= 0.7f) 
        {
            Stars = 3;
        }
        else if (performanceRatio >= 0.4f) 
        {
            Stars = 2;
        }
        else 
        {
            Stars = 1;
        }

        Debug.Log($"ScoreManager: Result -> Score: {FinalScore}, Stars: {Stars}, Bonus: {BonusPoints}, Ratio: {performanceRatio:P}");
        OnResultCalculated?.Invoke(Stars, FinalScore, BonusPoints);
    }

    public void ResetScore()
    {
        BonusPoints = 0;
        FinalScore = 0;
        Stars = 0;
    }
}
