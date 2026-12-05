using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SteamingMinigame : MonoBehaviour
{
    EspressoMachine espressoMachine;

    public Toggle[] toggles;

    public TextMeshProUGUI currentTemp;

    private GameObject CoffeeObj;
    private CoffeeCup currCup;

    public void setMachine(EspressoMachine target)
    {
        espressoMachine = target;
    }

    void Awake()
    {
        CoffeeObj = espressoMachine.getSteamingCup();
        currCup = CoffeeObj.GetComponent<CoffeeCup>();

        foreach (Toggle toggle in toggles)
        {
            Toggle currentToggle = toggle;

            currentToggle.onValueChanged.AddListener((isOn) => OnToggleChanged(isOn, currentToggle));
        }
    }

    void Update()
    {
        currentTemp.SetText("Curent Temp: "+currCup.MilkScore);
    }

    public void OnToggleChanged(bool isOn, Toggle thisToggle)
    {
        if(isOn)
        {
            currCup.MilkScore += thisToggle.GetComponent<SteamingInfo>().amount;
        } 
        else
        {
            currCup.MilkScore -= thisToggle.GetComponent<SteamingInfo>().amount;
        }
    }

}
