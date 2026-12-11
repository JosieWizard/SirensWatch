using Mono.Cecil;
using UnityEngine;

public class MinigameManager : MonoBehaviour
{
    public GameObject SteamingGame;
    public GameObject SyrupGame;
    public GameObject EspressoGame;
    public PlayerCamera cameraControl;
    public PlayerMovement movementControl;

    public void ToggleMinigame(Minigame game, IInteractable target)
{
        if (game == null)
        {
            Debug.LogError("No minigame is assigned.");
            return;
        }

        if (game.gameObject.activeInHierarchy)
        {
            game.OnMinigameClosed();
            game.gameObject.SetActive(false);
            UnlockCamera();
            return;
        }

        if(game.gameObject == SteamingGame && target.getHeldCup().GetComponent<CoffeeCup>().MilkScore != 0)
        {
            return;
        }
        
        game.SetTarget(target);
        game.gameObject.SetActive(true);
        LockCamera();
    }

    public void UnlockCamera()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        cameraControl.enabled = true;
        movementControl.enabled = true;
    }

    public void LockCamera()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        cameraControl.enabled = false;
        movementControl.enabled = false;
    }
}
