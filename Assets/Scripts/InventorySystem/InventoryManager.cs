using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public int maxStackItems = 10;
    public InventorySlot[] inventorySlots;
    public GameObject inventoryItemPrefab;
    public bool AddItem(Item item)
    {

        for (int i = 0; i < inventorySlots.Length; i++)
        {
            InventorySlot slot = inventorySlots[i];
            InventoryItem itemSlot = slot.GetComponentInChildren<InventoryItem>();

            if (itemSlot != null && itemSlot.item == item && itemSlot.count < maxStackItems && itemSlot.item.stackable == true)
            {
                itemSlot.count++;
                itemSlot.RefreshCount();
                return true;
            }
        }

        for (int i = 0; i < inventorySlots.Length; i++)
        {
            InventorySlot slot = inventorySlots[i];
            InventoryItem itemSlot = slot.GetComponentInChildren<InventoryItem>();

            if (itemSlot == null)
            {
                SpawnNewItem(item, slot);
                return true;
            }
        }

        return false;
    }

    private void SpawnNewItem (Item item, InventorySlot slot)
    {
        GameObject newItemGo = Instantiate(inventoryItemPrefab, slot.transform);
        InventoryItem inventoryItem = newItemGo.GetComponent<InventoryItem>();
        inventoryItem.InitialiseItem(item);
    }

    public bool RemoveItem(Item itemToRemove, int amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        int remainingToRemove = amount;
    
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            InventorySlot slot = inventorySlots[i];
            InventoryItem itemSlot = slot.GetComponentInChildren<InventoryItem>(); 

            if (itemSlot != null && itemSlot.item == itemToRemove)
            {
                int amountToRemoveFromSlot = Mathf.Min(remainingToRemove, itemSlot.count);
            
                itemSlot.RemoveCount(amountToRemoveFromSlot);
            
                remainingToRemove -= amountToRemoveFromSlot;
            
                if (remainingToRemove <= 0)
                {
                    return true;
                }
            }
        }   
    
        if (remainingToRemove > 0)
        {
            return false; 
        }
    
        return true;
    }
}
