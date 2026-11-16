using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    
    //public AudioClip MenuMusic;
    void Awake()
    {
        //AudioManager.Instance.PlayMusic(MenuMusic);
    }
    public void OnPlayClicked()
    {
        //UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
    }
    public void OnSettingsMenuClicked()
    {
        
    }
    public void OnTestClicked()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Testing");
    }
    public void OnExit()
    {
        Application.Quit();
    }

}
