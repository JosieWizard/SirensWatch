using UnityEngine;

public class Station : MonoBehaviour, IInteractable
{
    public InventoryManager Inventory;
    public MinigameManager Minigames;

    public Minigame minigame;

    public GameObject SyrupCup;

    private GameObject storedSyrupCup;
    private ItemSO storedSyrupItem;

    public ItemSO CoffeeCup;

    private void Awake()
    {
        SyrupCup.SetActive(false);
    }

    public GameObject getSyrupCup()
    {
        return storedSyrupCup;
    }

    public void Interact()
    {
        PlaceCoffeeCup();
    }

    public void PlaceCoffeeCup()
    {

        if(SyrupCup.activeInHierarchy && !Minigames.SyrupGame.activeInHierarchy && Inventory.getHeldItem() == null)
        {
            if(Input.GetMouseButtonDown(0))
            {
                Inventory.PlaceEquippedItem();
                SyrupCup.SetActive(false);
                Inventory.PickupPlacedItem(storedSyrupCup, storedSyrupItem);
                return;
            }
        }

        if(!SyrupCup.activeInHierarchy && !Minigames.SyrupGame.activeInHierarchy && Inventory.getHeldItem() != null)
        {
            if(Inventory.getHeldItem() == CoffeeCup && Input.GetMouseButtonDown(0))
            {
                storedSyrupCup = Inventory.getHeldObject();
                storedSyrupItem = Inventory.getHeldItem();
                Inventory.PlaceEquippedItem();
                SyrupCup.SetActive(true);
                return;
            }
        }

        if(SyrupCup.activeInHierarchy && Input.GetKeyDown(KeyCode.E))
        {
            Minigames.ToggleMinigame(minigame, this);
        } 

    }

    public GameObject getHeldCup()
    {
        return storedSyrupCup;
    }
}
