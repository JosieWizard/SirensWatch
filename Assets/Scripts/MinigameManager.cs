using UnityEngine;

public class MinigameManager : MonoBehaviour
{
    public GameObject SteamingGame;
    public GameObject SyrupGame;
    public GameObject EspressoGame;
    public PlayerCamera cameraControl;
    public PlayerMovement movementControl;

    public bool IsMinigameOpen => currentGame != null && currentGame.gameObject.activeInHierarchy;

    private Minigame currentGame;

    public void CloseCurrentMinigame()
    {
        currentGame.OnMinigameClosed();
        currentGame.gameObject.SetActive(false);
        currentGame = null;
        UnlockCamera();
    }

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
            currentGame = null;
            UnlockCamera();
            return;
        }

        if(game.gameObject == SteamingGame && target.getHeldCup().GetComponent<CoffeeCup>().MilkScore != 0)
        {
            return;
        }
        
        currentGame = game;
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

    public Minigame getCurrentGame()
    {
        if(currentGame == null)
            return null;
        return currentGame;
    }
}
