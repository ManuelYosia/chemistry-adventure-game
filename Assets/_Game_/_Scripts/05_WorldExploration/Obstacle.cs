using UnityEngine;

/// <summary>
/// Handles obstacle interactions where the player is penalized with a time deduction upon collision.
/// </summary>
public class Obstacle : MonoBehaviour
{
    [Header("Penalty Settings")]
    [Tooltip("Amount of time in seconds to deduct from the timer.")]
    public float penaltyTime = 10f;
    
    [Tooltip("Cooldown period in seconds to prevent rapid time deduction while in contact.")]
    public float penaltyCooldown = 1.5f;

    [Header("Detection Settings")]
    [Tooltip("If true, uses OnTriggerEnter2D. If false, uses OnCollisionEnter2D.")]
    public bool useTrigger = false;

    private float lastPenaltyTime = -999f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!useTrigger && collision.gameObject.CompareTag("Player"))
        {
            TryApplyPenalty();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (useTrigger && other.CompareTag("Player"))
        {
            TryApplyPenalty();
        }
    }

    private void TryApplyPenalty()
    {
        if (Time.time >= lastPenaltyTime + penaltyCooldown)
        {
            ApplyPenalty();
        }
    }

    private void ApplyPenalty()
    {
        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.DeductTime(penaltyTime);
            lastPenaltyTime = Time.time;
            
            Debug.Log($"<color=red>Obstacle:</color> Player collided! Deducted {penaltyTime}s. Cooldown active for {penaltyCooldown}s.");
        }
        else
        {
            Debug.LogWarning("Obstacle: TimerManager Instance not found. Cannot deduct time.");
        }
    }
}
