using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{

    private AudioSource audioSource;
    public AudioClip soundEffect;
    public GameObject settingsMenu;
    public GameObject creditsMenu;
    
    //public AudioClip MenuMusic;
    void Awake()
    {
        //AudioManager.Instance.PlayMusic(MenuMusic);
        audioSource = GetComponent<AudioSource>();
    }
    public void OnPlayClicked()
    {
        audioSource.PlayOneShot(soundEffect);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
    }
    public void OnSettingsMenuClicked()
    {
        audioSource.PlayOneShot(soundEffect);
        settingsMenu.SetActive(true);
    }
    public void OnTestClicked()
    {
        audioSource.PlayOneShot(soundEffect);
        creditsMenu.SetActive(true);
    }
    public void OnExit()
    {
        audioSource.PlayOneShot(soundEffect);
        Application.Quit();
    }

}
