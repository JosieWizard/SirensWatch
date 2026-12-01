using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{

    private AudioSource audioSource;
    public AudioClip soundEffect;
    public GameObject settingsMenu;
    public GameObject nuhUh;
    
    //public AudioClip MenuMusic;
    void Awake()
    {
        //AudioManager.Instance.PlayMusic(MenuMusic);
        audioSource = GetComponent<AudioSource>();
    }
    public void OnPlayClicked()
    {
        //UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
        audioSource.PlayOneShot(soundEffect);
        nuhUh.SetActive(true);
    }
    public void OnSettingsMenuClicked()
    {
        settingsMenu.SetActive(true);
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
