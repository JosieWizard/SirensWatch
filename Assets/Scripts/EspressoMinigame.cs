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
