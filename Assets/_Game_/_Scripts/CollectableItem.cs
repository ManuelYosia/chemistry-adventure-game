using UnityEngine;

public class CollectableItem : MonoBehaviour
{
    public enum ItemType { Element, PaperPiece }
    public ItemType itemType;

    [Header("Data")]
    public ElementData elementData; // Used if type is Element
    public int timeBonusOverride = 0; // If 0, uses bonusAmount from LevelData

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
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
        Debug.Log("CollectableItem: Added " + bonus + "s time bonus.");
    }
}
