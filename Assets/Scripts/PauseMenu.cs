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
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    public void ResumeButton()
    {
        Debug.Log("i hit da resume button");
        container.SetActive(false);
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void QuitButton()
    {
        Debug.Log("i hit da quit button");
        Application.Quit();
    }
    
}
