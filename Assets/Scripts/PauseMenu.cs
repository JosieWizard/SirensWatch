using System.Runtime.CompilerServices;
using UnityEngine;
public class PauseMenu : MonoBehaviour
{
    public GameObject container;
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
    }

    public void ResumeButton()
    {
        Debug.Log("i hit da resume button");
        container.SetActive(false);
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void QuitButton()
    {
        Debug.Log("i hit da quit button");
        Application.Quit();
    }
    
}
