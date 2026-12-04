using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;

public class EspressoMachine : MonoBehaviour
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

    public void PlaceCoffeeCup()
    {

        if(EspressoCup.activeInHierarchy && !Minigames.EspressoGame.activeInHierarchy)
        {
            if(Input.GetMouseButtonDown(0))
            {
                Inventory.PlaceEquippedItem();
                EspressoCup.SetActive(false);
                Inventory.PickupPlacedItem(storedEspressoCup, storedEspressoItem);
                return;
            }
        }
        if(MilkCup.activeInHierarchy && !Minigames.EspressoGame.activeInHierarchy)
        {
            if(Input.GetMouseButtonDown(1))
            {
                Inventory.PlaceEquippedItem();
                MilkCup.SetActive(false);
                Inventory.PickupPlacedItem(storedMilkCup, storedMilkItem);
                return;
            }
        }

        if(!EspressoCup.activeInHierarchy && !Minigames.EspressoGame.activeInHierarchy)
        {
            if(Inventory.getHeldItem() == CoffeeCup && Input.GetMouseButtonDown(0))
            {
                storedEspressoCup = Inventory.getHeldObject();
                Debug.Log("Finding held item: "+Inventory.getHeldItem());
                storedEspressoItem = Inventory.getHeldItem();
                Debug.Log("stored: "+storedEspressoItem);
                Inventory.PlaceEquippedItem();
                EspressoCup.SetActive(true);
                return;
            }
        }
        if(!MilkCup.activeInHierarchy && !Minigames.EspressoGame.activeInHierarchy)
        {
            if(Inventory.getHeldItem() == CoffeeCup && Input.GetMouseButtonDown(1))
            {
                storedMilkCup = Inventory.getHeldObject();
                Debug.Log("Finding held item: "+Inventory.getHeldItem());
                storedMilkItem = Inventory.getHeldItem();
                Debug.Log("stored: "+storedMilkItem);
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
            Minigames.StartSteamingGame();
        }

    }

    public GameObject getEspressoCup()
    {
        return storedEspressoCup;
    }
}
