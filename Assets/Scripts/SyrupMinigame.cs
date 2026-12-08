using TMPro;
using UnityEngine;

public class SyrupMinigame : Minigame
{
    Station syrupBar;
    public TextMeshProUGUI currSyrupText;

    void Update()
    {
        GameObject CoffeeObj = syrupBar.getSyrupCup();
        CoffeeCup currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currSyrupText.SetText("Pump Total: "+currCup.SyrupTotal);
    }

    public void onPumpSyrup()
    {
        GameObject CoffeeObj = syrupBar.getSyrupCup();
        CoffeeCup currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currCup.SyrupTotal += 1f;
    }

    public override void SetTarget(IInteractable target)
    {
        syrupBar = (Station)target;
    }
}
