using UnityEngine;

public class SettingsMenu : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip soundEffect;
    public GameObject settingsMenu;
    
    public void BackButton()
    {
        audioSource.PlayOneShot(soundEffect);
        settingsMenu.SetActive(false);
    }

}
