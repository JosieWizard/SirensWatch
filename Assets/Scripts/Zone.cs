using System.Collections;
using TMPro;
using UnityEngine;

public class Zone : MonoBehaviour, IInteractable
{
    public InventoryManager Inventory;

    public GameObject GoneCup;

    public ItemSO CoffeeCup;

    private GameObject storedGoneCup;
    private ItemSO storedGoneItem;

    public OrderManager orderManager;

    public ParticleSystem ps;

    public TextMeshProUGUI verifyText;

    void Awake()
    {
        verifyText.SetText(" ");
        GoneCup.SetActive(false);
    }

    public void Interact()
    {
        PlaceCoffeeCup();
    }

    public void PlaceCoffeeCup()
    {

        if(Inventory.getHeldItem() != null)
        {
            if(Inventory.getHeldItem() == CoffeeCup && Input.GetMouseButtonDown(0))
            {
                storedGoneCup = Inventory.getHeldObject();
                storedGoneItem = Inventory.getHeldItem();
                Inventory.PlaceEquippedItem();
                GoneCup.SetActive(true);

                if(orderManager.getCurrentOrder() != null)
                {
                    StartCoroutine(ScoreOrder(orderManager.getCurrentOrder()));
                }

                return;
            }
        }

    }

    IEnumerator ScoreOrder(Order currOrder)
    {
        orderManager.GenerateOrder();

        CoffeeCup scoredCup = storedGoneCup.GetComponent<CoffeeCup>();

        if(scoredCup.MilkScore == currOrder.milkTemp)
        {
            verifyText.SetText("+100: Correct Milk");
            orderManager.addScore(100);
            yield return new WaitForSeconds(2f);
        }

        if(scoredCup.ShotTotal == currOrder.shotAmnt)
        {
            verifyText.SetText("+100: Correct Shots");
            orderManager.addScore(100);
            yield return new WaitForSeconds(2f);
        }

        if(scoredCup.SyrupTotal == currOrder.syrupAmnt)
        {
            verifyText.SetText("+100: Correct Syrup");
            orderManager.addScore(100);
        }

        yield return new WaitForSeconds(2f);

        ps.Clear();
        GoneCup.SetActive(false);
        ps.Play();
        verifyText.SetText(" ");
    }

    public GameObject getHeldCup()
    {
        return storedGoneCup;
    }
}
