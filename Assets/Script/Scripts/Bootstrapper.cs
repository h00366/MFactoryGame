using UnityEngine;
using System.Collections.Generic;
using FactoryIdle.Data;

public class Bootstrapper : MonoBehaviour
{
    [Header("References")]
    public ItemDatabase itemDatabase;

    [Header("Test Settings")]
    public int testItemId = 1;

    void Start()
    {
        Debug.Log("===== BOOTSTRAP START =====");

        TestItemDatabase();

        Debug.Log("===== BOOTSTRAP END =====");
    }

    void TestItemDatabase()
    {
        Debug.Log("Testing ItemDatabase...");

        var allItems = itemDatabase.GetAllItems();

        if (allItems == null)
        {
            Debug.LogError("ItemDatabase returned null list.");
            return;
        }

        Debug.Log($"Total Items Loaded: {allItems.Count}");

        var item = itemDatabase.GetItem(testItemId);

        if (item == null)
        {
            Debug.LogWarning($"Item with id {testItemId} not found.");
        }
        else
        {
            Debug.Log($"Item[{item.id}] {item.itemName} | type={item.itemType} | price={item.price}");
        }

        var smelting = itemDatabase.GetProcessableItems("Smelting");
        Debug.Log($"Smelting Items: {smelting.Count}");

        var crafting = itemDatabase.GetProcessableItems("Crafting");
        Debug.Log($"Crafting Items: {crafting.Count}");
    }
}