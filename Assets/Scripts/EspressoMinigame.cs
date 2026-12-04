using UnityEngine;
using UnityEngine.UI;

public class EspressoMinigame : MonoBehaviour
{

    EspressoMachine espressoMachine;

    public void setMachine(EspressoMachine target)
    {
        espressoMachine = target;
    }

    public void onOneShot()
    {
        Debug.Log("one shot pressed");
        GameObject CoffeeObj = espressoMachine.getEspressoCup();
        CoffeeCup currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currCup.ShotTotal += 1f;
    }

    public void onTwoShot()
    {
        Debug.Log("two shot pressed");
        GameObject CoffeeObj = espressoMachine.getEspressoCup();
        CoffeeCup currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currCup.ShotTotal += 2f;
    }

    public void onThreeShot()
    {
        Debug.Log("three shot pressed");
        GameObject CoffeeObj = espressoMachine.getEspressoCup();
        CoffeeCup currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currCup.ShotTotal += 3f;
    }
}
