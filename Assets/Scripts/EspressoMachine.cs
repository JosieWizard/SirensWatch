using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;

public class EspressoMachine : MonoBehaviour, IInteractable
{
    public InventoryManager Inventory;
    public MinigameManager Minigames;

    public Minigame minigame;

    public GameObject Cup;

    private GameObject storedCup;
    private ItemSO storedItem;

    public ItemSO CoffeeCup;

    private bool isSteamingGame = false;

    private void Awake()
    {
        Cup.SetActive(false);
        if(minigame.GetComponent<SteamingMinigame>() != null)
        {  
           isSteamingGame = true; 
        }
    }

    public void Interact()
    {
        PlaceCoffeeCup();
    }

    public void PlaceCoffeeCup()
    {

        if(Cup.activeInHierarchy && !minigame.gameObject.activeInHierarchy && Inventory.getHeldItem() == null)
        {
            if(Input.GetMouseButtonDown(0))
            {
                Inventory.PlaceEquippedItem();
                Cup.SetActive(false);
                Inventory.PickupPlacedItem(storedCup, storedItem);

                storedCup = null;
                storedItem = null;

                return;
            }
        }

        if(!Cup.activeInHierarchy && !minigame.gameObject.activeInHierarchy && Inventory.getHeldItem() != null)
        {
            if(Inventory.getHeldItem() == CoffeeCup && Input.GetMouseButtonDown(0))
            {
                if(isSteamingGame && Inventory.getHeldObject().GetComponent<CoffeeCup>().MilkScore > 0)
                    return;
                storedCup = Inventory.getHeldObject();

                storedItem = Inventory.getHeldItem();

                Inventory.PlaceEquippedItem();
                Cup.SetActive(true);
                return;
            }
        }

        if(Cup.activeInHierarchy && Input.GetKeyDown(KeyCode.E))
        {
            Minigames.ToggleMinigame(minigame, this);
        } 
    }

    public GameObject getEspressoCup()
    {
        return storedCup;
    }

    public GameObject getSteamingCup()
    {
        return storedCup;
    }

    public GameObject getHeldCup()
    {
        return storedCup;
    }
}
