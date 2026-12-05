using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;

public class EspressoMachine : MonoBehaviour, IInteractable
{
    public InventoryManager Inventory;
    public MinigameManager Minigames;

    public GameObject EspressoCup;
    public GameObject MilkCup;

    private GameObject storedEspressoCup;
    private GameObject storedMilkCup;
    private ItemSO storedEspressoItem;
    private ItemSO storedMilkItem;

    public ItemSO CoffeeCup;

    private void Awake()
    {
        EspressoCup.SetActive(false);
        MilkCup.SetActive(false);
    }

    public void Interact()
    {
        PlaceCoffeeCup();
    }

    public void PlaceCoffeeCup()
    {

        if(EspressoCup.activeInHierarchy && !Minigames.EspressoGame.activeInHierarchy && Inventory.getHeldItem() == null)
        {
            if(Input.GetMouseButtonDown(0))
            {
                Inventory.PlaceEquippedItem();
                EspressoCup.SetActive(false);
                Inventory.PickupPlacedItem(storedEspressoCup, storedEspressoItem);

                storedEspressoCup = null;
                storedEspressoItem = null;

                return;
            }
        }
        if(MilkCup.activeInHierarchy && !Minigames.SteamingGame.activeInHierarchy && Inventory.getHeldItem() == null)
        {
            if(Input.GetMouseButtonDown(1))
            {
                Inventory.PlaceEquippedItem();
                MilkCup.SetActive(false);
                Inventory.PickupPlacedItem(storedMilkCup, storedMilkItem);

                Minigames.SteamingGame.GetComponent<SteamingMinigame>().ClearToggles();

                return;
            }
        }

        if(!EspressoCup.activeInHierarchy && !Minigames.EspressoGame.activeInHierarchy && Inventory.getHeldItem() != null)
        {
            if(Inventory.getHeldItem() == CoffeeCup && Input.GetMouseButtonDown(0))
            {
                storedEspressoCup = Inventory.getHeldObject();

                storedEspressoItem = Inventory.getHeldItem();

                Inventory.PlaceEquippedItem();
                EspressoCup.SetActive(true);
                return;
            }
        }
        if(!MilkCup.activeInHierarchy && !Minigames.SteamingGame.activeInHierarchy && Inventory.getHeldItem() != null && Inventory.getHeldObject().GetComponent<CoffeeCup>().MilkScore == 0)
        {
            if(Inventory.getHeldItem() == CoffeeCup && Input.GetMouseButtonDown(1))
            {
                storedMilkCup = Inventory.getHeldObject();

                storedMilkItem = Inventory.getHeldItem();

                Inventory.PlaceEquippedItem();
                MilkCup.SetActive(true);
                return;
            }
        }

        if(EspressoCup.activeInHierarchy && Input.GetKeyDown(KeyCode.E))
        {
            Minigames.StartEspressoGame(this);
        } 
        if(MilkCup.activeInHierarchy && Input.GetKeyDown(KeyCode.F))
        {

            Minigames.StartSteamingGame(this);
        }

    }

    public GameObject getEspressoCup()
    {
        return storedEspressoCup;
    }

    public GameObject getSteamingCup()
    {
        return storedMilkCup;
    }
}
