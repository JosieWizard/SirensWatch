using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EspressoMinigame : Minigame
{

    public TextMeshProUGUI currShotText;
    EspressoMachine espressoMachine;

    void Update()
    {
        GameObject CoffeeObj = espressoMachine.getEspressoCup();
        CoffeeCup currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currShotText.SetText(currCup.ShotTotal.ToString());
    }

    public override void SetTarget(IInteractable target)
    {
        espressoMachine = (EspressoMachine)target;
    }

    public void onOneShot()
    {
        GameObject CoffeeObj = espressoMachine.getEspressoCup();
        CoffeeCup currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currCup.ShotTotal += 1f;
        espressoMachine.playSpecialSound();
    }

    public void onTwoShot()
    {
        GameObject CoffeeObj = espressoMachine.getEspressoCup();
        CoffeeCup currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currCup.ShotTotal += 2f;
        espressoMachine.playSpecialSound();
    }

    public void onThreeShot()
    {
        GameObject CoffeeObj = espressoMachine.getEspressoCup();
        CoffeeCup currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currCup.ShotTotal += 3f;
        espressoMachine.playSpecialSound();
    }
}
