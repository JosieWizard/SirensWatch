using UnityEngine;

public class MinigameManager : MonoBehaviour
{
    public GameObject SteamingGame;
    public GameObject SyrupGame;
    public GameObject EspressoGame;
    public PlayerCamera cameraControl;
    public PlayerMovement movementControl;

    public void StartSteamingGame(EspressoMachine machine)
    {
        if(SteamingGame.activeInHierarchy)
        {
            SteamingGame.SetActive(false);
            UnlockCamera();
        } else
        {
            SteamingGame.GetComponent<SteamingMinigame>().setMachine(machine);
            SteamingGame.SetActive(true);
            LockCamera();
        }
    }

    public void StartSyrupGame(Station station)
    {
        if(SyrupGame.activeInHierarchy)
        {
            SyrupGame.SetActive(false);
            UnlockCamera();
        } else
        {
            SyrupGame.GetComponent<SyrupMinigame>().setStation(station);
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
