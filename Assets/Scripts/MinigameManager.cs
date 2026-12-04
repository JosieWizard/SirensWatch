using UnityEngine;

public class MinigameManager : MonoBehaviour
{
    public GameObject SteamingGame;
    public GameObject SyrupGame;
    public GameObject EspressoGame;
    public PlayerCamera cameraControl;
    public PlayerMovement movementControl;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.X))
        {
            StartSyrupGame();
        }
    }

    public void StartSteamingGame()
    {
        if(SteamingGame.activeInHierarchy)
        {
            SteamingGame.SetActive(false);
            UnlockCamera();
        } else
        {
            SteamingGame.SetActive(true);
            LockCamera();
        }
    }

    public void StartSyrupGame()
    {
        if(SyrupGame.activeInHierarchy)
        {
            SyrupGame.SetActive(false);
            UnlockCamera();
        } else
        {
            SyrupGame.SetActive(true);
            LockCamera();
        }
    }

    public void StartEspressoGame(EspressoMachine machine)
    {
        if(EspressoGame.activeInHierarchy)
        {
            EspressoGame.SetActive(false);
            UnlockCamera();
        } else
        {
            EspressoGame.SetActive(true);
            EspressoGame.GetComponent<EspressoMinigame>().setMachine(machine);
            LockCamera();
        }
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
