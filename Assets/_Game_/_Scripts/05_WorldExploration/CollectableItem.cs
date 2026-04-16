using UnityEngine;

public class CollectableItem : MonoBehaviour
{
    public enum ItemType { Element, PaperPiece }
    public ItemType itemType;
    public SpriteRenderer spriteRenderer;

    [Header("Data")]
    public ElementData elementData; // Used if type is Element
    public int timeBonusOverride = 0; // If 0, uses bonusAmount from LevelData

    [Header("Task Settings")]
    public string collectableID; // Matches targetInteractableID for exploration tasks

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (itemType == ItemType.Element)
        {
            spriteRenderer.sprite = elementData.icon;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Restricted access: Items can only be collected after the game loop officially starts
            if (TaskManager.Instance == null || !TaskManager.Instance.IsGameLoopStarted)
            {
                return;
            }

            Collect();
        }
    }

    private void Collect()
    {
        // 1. Check if this collection completes an exploration task
        CheckExplorationTask();

        // 2. Process item data
        switch (itemType)
        {
            case ItemType.Element:
                if (InventoryManager.Instance.AddItem(elementData))
                {
                    Destroy(gameObject);
                }
                break;

            case ItemType.PaperPiece:
                ApplyTimeBonus();
                Destroy(gameObject);
                break;
        }
    }

    private void CheckExplorationTask()
    {
        if (TaskManager.Instance == null || string.IsNullOrEmpty(collectableID)) return;

        TaskData current = TaskManager.Instance.CurrentTask;
        if (current != null && current.type == TaskData.TaskType.Exploration)
        {
            ExplorationTaskData exploration = current as ExplorationTaskData;
            if (exploration != null && exploration.targetInteractableID == collectableID)
            {
                TaskManager.Instance.CompleteTask();
            }
        }
    }

    private void ApplyTimeBonus()
    {
        if (TimerManager.Instance == null) return;

        int bonus = timeBonusOverride;

        // If no override, try to get from LevelData via TaskManager

        if (bonus <= 0 && TaskManager.Instance != null && TaskManager.Instance.CurrentLevelData != null)
        {
            bonus = TaskManager.Instance.CurrentLevelData.bonusAmount;
        }

        // Default to 60 if still 0
        if (bonus <= 0) bonus = 60;

        TimerManager.Instance.AddTime(bonus);
    }
}
