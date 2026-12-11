using System.Collections.Generic;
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

    public AudioSource voiceInUrHead;
    public AudioClip pickupSound;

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

    public bool AddItem(ItemSO itemToAdd, GameObject objectToAdd)
    {
        foreach(Slot slot in hotbarSlots)
        {
            if(!slot.HasItem())
            {
                slot.SetItem(itemToAdd);
                slot.SetObject(objectToAdd);
                return true;
            }
        }
        return false;
    }

    public void RemoveItems()
    {
        foreach(Slot slot in hotbarSlots)
        {
            if(slot.HasItem())
            {
                slot.Remove();
            }
        }
    }

    private void Pickup()
    {
        if(lookedAtRenderer != null && Input.GetMouseButtonDown(0))
        {
            Item item = lookedAtRenderer.GetComponent<Item>();
            if(item != null)
            {
                if(AddItem(item.item, item.gameObject))
                {
                    item.gameObject.SetActive(false);
                    voiceInUrHead.PlayOneShot(pickupSound);
                    EquipHandItem();
                } 
                else
                {
                    Debug.Log("inventory full");
                }
                
            }
        }
    }

    public bool PickupPlacedItem(GameObject gameObject, ItemSO item)
    {
        if(item != null && AddItem(item, gameObject))
        {
            EquipHandItem();
            return true;
        }
        return false;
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
        //GameObject prefab = itemSO.itemPrefab;

        GameObject prefab = equippedSlot.GetObject();

        if(prefab == null) return;

        prefab.transform.position = Camera.main.transform.position + Camera.main.transform.forward;
        prefab.transform.rotation = Quaternion.identity;
        prefab.SetActive(true);
        GameObject dropped = prefab;

        Item item = dropped.GetComponent<Item>();
        item.item = itemSO;

        equippedSlot.ClearSlot();

        EquipHandItem();
    }

    public void PlaceEquippedItem()
    {
        Slot equippedSlot = hotbarSlots[equippedHotbarIndex];
        
        if(!equippedSlot.HasItem()) return;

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

    public ItemSO getHeldItem()
    {
        Slot equippedSlot = hotbarSlots[equippedHotbarIndex];
        ItemSO itemSO = equippedSlot.GetItem();
        return itemSO;
    }

    public GameObject getHeldObject()
    {
        Slot equippedSlot = hotbarSlots[equippedHotbarIndex];
        GameObject gameObj = equippedSlot.GetObject();
        return gameObj;
    }
}
