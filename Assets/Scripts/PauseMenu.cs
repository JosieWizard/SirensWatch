using System.Runtime.CompilerServices;
using UnityEngine;
public class PauseMenu : MonoBehaviour
{
    public GameObject container;
    public GameObject settingsMenu;
    public GameObject keybindTooltips;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("i hit da pause button");
            container.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0;
        }

        if(Input.GetKeyDown(KeyCode.H))
        {
            if(keybindTooltips.activeInHierarchy)
            {
                keybindTooltips.SetActive(false);
            } else
            {
                keybindTooltips.SetActive(true);
            }
        }
    }

    public void ResumeButton()
    {
        Debug.Log("i hit da resume button");
        container.SetActive(false);
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void MainMenuButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Main Menu");
        Time.timeScale = 1;
    }

    public void SettingsButton()
    {
        settingsMenu.SetActive(true);
    }

    public void QuitButton()
    {
        Debug.Log("i hit da quit button");
        Application.Quit();
    }
    
}
