using UnityEngine;
using UnityEngine.Timeline;

public class EspressoMachine : MonoBehaviour
{
    public InventoryManager Inventory;
    public MinigameManager Minigames;

    public ItemSO CoffeeCup;

    public void PlaceCoffeeCup()
    {
        if(Inventory.getHeldItem() == CoffeeCup && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("lets start that espresso game");
            Minigames.StartEspressoGame();
        } 
        if(Inventory.getHeldItem() == CoffeeCup && Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("lets start that steaming game");
            Minigames.StartSteamingGame();
        }
    }
}
