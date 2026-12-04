using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Unity.VisualScripting;

public class Slot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public bool hovering;

    private ItemSO heldItem;
    private GameObject heldObject;

    private Image iconImage;

    private void Awake()
    {
        iconImage = transform.GetChild(0).GetComponent<Image>();
    }

    public ItemSO GetItem()
    {
        return heldItem;
    }

    public GameObject GetObject()
    {
        return heldObject;
    }

    public void SetItem(ItemSO item)
    {
        heldItem = item;

        UpdateSlot();
    }

    public void SetObject(GameObject gameObj)
    {
        heldObject = gameObj;
    }

    public void UpdateSlot()
    {
        if(iconImage == null)
        {
            iconImage = transform.GetChild(0).GetComponent<Image>();
        }

        if(heldItem != null)
        {
            iconImage.enabled = true;
            iconImage.sprite = heldItem.itemSprite;
        } else
        {
            iconImage.enabled = false;
        }
    }

    public void Remove()
    {
        ClearSlot();
    }

    public void ClearSlot()
    {
        heldItem = null;
        UpdateSlot();
    }

    public bool HasItem()
    {
        return heldItem != null;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false;
    }
}
