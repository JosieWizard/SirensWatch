using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SteamingMinigame : Minigame
{
    EspressoMachine espressoMachine;

    public Toggle[] toggles;

    public TextMeshProUGUI currentTemp;

    private GameObject CoffeeObj;
    private CoffeeCup currCup;

    public override void SetTarget(IInteractable target)
    {
        espressoMachine = (EspressoMachine)target;
    }

    public override void OnMinigameClosed()
    {
        ClearToggles();
    }

    void Awake()
    {
        foreach (Toggle toggle in toggles)
        {
            Toggle currentToggle = toggle;

            currentToggle.onValueChanged.AddListener((isOn) => OnToggleChanged(isOn, currentToggle));
        }
    }

    void Update()
    {
        CoffeeObj = espressoMachine.getSteamingCup();
        currCup = CoffeeObj.GetComponent<CoffeeCup>();
        currentTemp.SetText(currCup.MilkScore.ToString());
    }

    public void OnToggleChanged(bool isOn, Toggle thisToggle)
    {
        if(isOn)
        {
            currCup.MilkScore += thisToggle.GetComponent<SteamingInfo>().amount;
            espressoMachine.playSpecialSound();
        } 
        else if(currCup != null)
        {
            currCup.MilkScore -= thisToggle.GetComponent<SteamingInfo>().amount;
        }
    }

    public void ClearToggles()
    {
        currCup = null;
        foreach (Toggle toggle in toggles)
        {
            toggle.isOn = false;
        }
    }
}
