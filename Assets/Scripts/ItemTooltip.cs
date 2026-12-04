using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ItemTooltip : MonoBehaviour
{
    public TextMeshProUGUI EspressoAmnt;
    public TextMeshProUGUI MilkAmnt;
    public TextMeshProUGUI SyrupAmnt;

    public InventoryManager Inventory;
    public ItemSO CoffeeCup;

    void Update()
    {
        
        if(Inventory.getHeldItem() == CoffeeCup)
        {
            GameObject CoffeeObject = Inventory.getHeldObject();
            CoffeeCup coffeeCup = CoffeeObject.GetComponent<CoffeeCup>();

            EspressoAmnt.SetText("Espresso: "+coffeeCup.ShotTotal);
            MilkAmnt.SetText("Milk: "+coffeeCup.MilkScore);
            SyrupAmnt.SetText("Syrup: "+coffeeCup.SyrupTotal);
        } else
        {
            EspressoAmnt.SetText(" ");
            MilkAmnt.SetText(" ");
            SyrupAmnt.SetText(" ");
        }
    }
}
