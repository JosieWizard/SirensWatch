using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public GameObject hotbarObj;
    public GameObject inventorySlotParent;

    private List<Slot> hotbarSlots = new List<Slot>();

    public float pickupRange = 3f;
    //private Item lookedAtItem = null;
    public Material highlightMaterial;
    private Material originalMaterial;
    private Renderer lookedAtRenderer = null;

    private int equippedHotbarIndex = 0; //0-2
    public float equippedOpacity = 0.9f;
    public float normalOpacity = 0.58f;
    public Transform hand;
    private GameObject currentHandItem;

    private void Awake()
    {
        hotbarSlots.AddRange(inventorySlotParent.GetComponentsInChildren<Slot>());
    }

    void Update()
    {
        DetectLookedItem();
        Pickup();

        HandleHotBarSelection();
        HandleDropEquippedItem();
        UpdateHotbarOpacity();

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

    private void Pickup()
    {
        if(lookedAtRenderer != null && Input.GetKeyDown(KeyCode.E))
        {
            Item item = lookedAtRenderer.GetComponent<Item>();
            if(item != null)
            {
                AddItem(item.item);
                Destroy(item.gameObject);
                EquipHandItem();
            }
        }
    }

    private void DetectLookedItem()
    {
        if(lookedAtRenderer != null)
        {
            lookedAtRenderer.material = originalMaterial;
            lookedAtRenderer = null;
            originalMaterial = null;
        }

        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        if(Physics.Raycast (ray, out RaycastHit hit, pickupRange))
        {
            Item item = hit.collider.GetComponent<Item>();
            if(item != null)
            {
                Renderer rend = item.GetComponent<Renderer>();
                if(rend != null)
                {
                    originalMaterial = rend.material;
                    rend.material = highlightMaterial;
                    lookedAtRenderer = rend;
                }
            }
        }
    }

    private void UpdateHotbarOpacity()
    {
        for(int i = 0; i < hotbarSlots.Count; i++)
        {
            UnityEngine.UI.Image icon = hotbarSlots[i].GetComponent<UnityEngine.UI.Image>();
            if(icon != null)
            {
                icon.color = (i == equippedHotbarIndex) ? new Color(1, 1, 1, equippedOpacity) : new Color(1, 1, 1, normalOpacity);
            }
        }
    }

    private void HandleHotBarSelection()
    {
        for(int i = 0; i < 3; i++)
        {
            if(Input.GetKeyDown((i + 1).ToString()))
            {
                equippedHotbarIndex = i;
                UpdateHotbarOpacity();
                EquipHandItem();
            }
        }
    }

    private void HandleDropEquippedItem()
    {
        if(!Input.GetKeyDown(KeyCode.Q)) return;

        Slot equippedSlot = hotbarSlots[equippedHotbarIndex];

        if(!equippedSlot.HasItem()) return;

        ItemSO itemSO = equippedSlot.GetItem();
        GameObject prefab = itemSO.itemPrefab;

        if(prefab == null) return;

        GameObject dropped = Instantiate(prefab, Camera.main.transform.position + Camera.main.transform.forward, Quaternion.identity);

        Item item = dropped.GetComponent<Item>();
        item.item = itemSO;

        equippedSlot.ClearSlot();

        EquipHandItem();
    }

    private void EquipHandItem()
    {
        if(currentHandItem != null) Destroy(currentHandItem);

        Slot equippedSlot = hotbarSlots[equippedHotbarIndex];
        if(!equippedSlot.HasItem()) return;

        ItemSO item = equippedSlot.GetItem();
        if(item.handItemPrefab == null) return;

        currentHandItem = Instantiate(item.handItemPrefab, hand);
        currentHandItem.transform.localPosition = Vector3.zero;
        currentHandItem.transform.localRotation = Quaternion.identity;
    }
}
