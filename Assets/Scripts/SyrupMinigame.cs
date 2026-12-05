using TMPro;
using UnityEngine;

public class SyrupMinigame : MonoBehaviour
{
    Station syrupBar;
    public TextMeshProUGUI currSyrupText;

    void Update()
    {
        GameObject CoffeeObj = syrupBar.getSyrupCup();
        CoffeeCup currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currSyrupText.SetText("Pump Total: "+currCup.SyrupTotal);
    }

    public void setStation(Station target)
    {
        syrupBar = target;
    }

    public void onPumpSyrup()
    {
        GameObject CoffeeObj = syrupBar.getSyrupCup();
        CoffeeCup currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currCup.SyrupTotal += 1f;
    }
}
