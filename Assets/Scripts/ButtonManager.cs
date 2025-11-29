using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    [SerializeField] private GameObject _motherSlime;
    [SerializeField] private GameObject _mainInventory;

    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private Item[] itemsToPickup;

    [SerializeField] private Crafting crafting;
    public void SpawnEnemy()
    {
        GameObject enemy = Instantiate(_motherSlime);
    }

    public void PickupItem(int id)
    {
        bool result = inventoryManager.AddItem(itemsToPickup[id]);
    }

    public void CraftChest()
    {
        crafting.TryCraftChest();
    }

}

