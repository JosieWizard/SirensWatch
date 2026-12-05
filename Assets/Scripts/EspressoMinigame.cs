using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EspressoMinigame : MonoBehaviour
{

    public TextMeshProUGUI currShotText;
    EspressoMachine espressoMachine;

    void Update()
    {
        GameObject CoffeeObj = espressoMachine.getEspressoCup();
        CoffeeCup currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currShotText.SetText("Shot Total: "+currCup.ShotTotal);
    }

    public void setMachine(EspressoMachine target)
    {
        espressoMachine = target;
    }

    public void onOneShot()
    {
        GameObject CoffeeObj = espressoMachine.getEspressoCup();
        CoffeeCup currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currCup.ShotTotal += 1f;
    }

    public void onTwoShot()
    {
        GameObject CoffeeObj = espressoMachine.getEspressoCup();
        CoffeeCup currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currCup.ShotTotal += 2f;
    }

    public void onThreeShot()
    {
        GameObject CoffeeObj = espressoMachine.getEspressoCup();
        CoffeeCup currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currCup.ShotTotal += 3f;
    }
}
