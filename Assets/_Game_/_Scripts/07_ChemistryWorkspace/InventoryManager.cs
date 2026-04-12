using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public List<InventorySlot> slots;
    public GameObject itemPrefab;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>
    /// Adds an element to the first available inventory slot.
    /// </summary>
    public bool AddItem(ElementData element)
    {
        foreach (InventorySlot slot in slots)
        {
            if (!slot.IsOccupied)
            {
                SpawnNewItem(element, slot);
                return true;
            }
        }

        Debug.LogWarning("InventoryManager: All slots are full!");
        return false;
    }

    public bool AddItem(CompoundData compound)
    {
        foreach (InventorySlot slot in slots)
        {
            if (!slot.IsOccupied)
            {
                SpawnNewItem(compound, slot);
                return true;
            }
        }

        Debug.LogWarning("InventoryManager: All slots are full!");
        return false;
    }

    private void SpawnNewItem(ElementData element, InventorySlot slot)
    {
        GameObject newItem = Instantiate(itemPrefab, slot.transform);
        DraggableItem draggableItem = newItem.GetComponent<DraggableItem>();
        draggableItem.Setup(element);
    }

    private void SpawnNewItem(CompoundData compound, InventorySlot slot)
    {
        GameObject newItem = Instantiate(itemPrefab, slot.transform);
        DraggableItem draggableItem = newItem.GetComponent<DraggableItem>();
        draggableItem.Setup(compound);
    }

    public bool HasItem(CompoundData compound)
    {
        foreach (InventorySlot slot in slots)
        {
            if (slot.IsOccupied)
            {
                DraggableItem item = slot.GetComponentInChildren<DraggableItem>();
                if (item != null && item.compoundData == compound)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public void RemoveItem(CompoundData compound)
    {
        foreach (InventorySlot slot in slots)
        {
            if (slot.IsOccupied)
            {
                DraggableItem item = slot.GetComponentInChildren<DraggableItem>();
                if (item != null && item.compoundData == compound)
                {
                    Destroy(item.gameObject);
                    return;
                }
            }
        }
    }
}
