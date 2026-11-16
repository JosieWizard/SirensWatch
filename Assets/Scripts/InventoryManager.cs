using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public ItemSO coffeeCup;

    public GameObject hotbarObj;
    public GameObject inventorySlotParent;

    private List<Slot> hotbarSlots = new List<Slot>();

    private void Awake()
    {
        hotbarSlots.AddRange(inventorySlotParent.GetComponentsInChildren<Slot>());
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            AddItem(coffeeCup);
        }

        if(Input.GetKeyDown(KeyCode.Q))
        {
            RemoveItems();
        }
    }

    public void AddItem(ItemSO itemToAdd)
    {
        foreach(Slot slot in hotbarSlots)
        {
            if(!slot.HasItem())
            {
                Debug.Log("hey i can add an item!");
                slot.SetItem(itemToAdd);
                return;
            }
        }
        Debug.Log("Inventory is full");
    }

    public void RemoveItems()
    {
        foreach(Slot slot in hotbarSlots)
        {
            if(slot.HasItem())
            {
                Debug.Log("kills it");
                slot.Remove();
            }
        }
        Debug.Log("Inventory Cleared");
    }
}
