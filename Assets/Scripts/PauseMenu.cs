using System.Runtime.CompilerServices;
using UnityEngine;
public class PauseMenu : MonoBehaviour
{
    public GameObject container;
    public GameObject settingsMenu;
    public GameObject keybindTooltips;

    public AudioSource audioSource;
    public AudioSource bgMusic;
    public AudioClip click;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bgMusic.Pause();
            container.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0;
        }
    }

    public void ResumeButton()
    {
        container.SetActive(false);
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        audioSource.PlayOneShot(click);
        bgMusic.UnPause();
    }

    public void MainMenuButton()
    {
        audioSource.PlayOneShot(click);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Main Menu");
        Time.timeScale = 1;
    }

    public void SettingsButton()
    {
        audioSource.PlayOneShot(click);
        settingsMenu.SetActive(true);
    }

    public void QuitButton()
    {
        audioSource.PlayOneShot(click);
        Application.Quit();
    }
    
}
