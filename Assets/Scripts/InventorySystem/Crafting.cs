using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crafting : MonoBehaviour
{
    public InventorySlot[] inventorySlots;
    public InventoryManager inventoryManager;

    public Item chestItemPrefab;
    public Item woodItem;       
    public Item starItem;

    private bool CheckIfMaterialsExist(Item material, int requiredAmount)
    {
        int currentAmount = 0;

        foreach (InventorySlot slot in inventorySlots)
        {
            InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();

            if (itemInSlot != null && itemInSlot.item == material)
            {
                currentAmount += itemInSlot.count;
            }
        }

        return currentAmount >= requiredAmount;
    }

    public void TryCraftChest()
    {
        int requiredWood = 5;

        if (CheckIfMaterialsExist(woodItem, requiredWood))
        {
            CraftChest(requiredWood);
        }
        else
        {
            Debug.Log("Can't craft Chest");
        }
    }
    
    private void CraftChest(int woodAmount)
    {
        inventoryManager.RemoveItem(woodItem, woodAmount);

        inventoryManager.AddItem(chestItemPrefab);
    }
}

