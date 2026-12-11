using UnityEngine;

public class CreditsMenu : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip soundEffect;
    public GameObject creditsMenu;
    public void BackButton()
    {
        audioSource.PlayOneShot(soundEffect);
        creditsMenu.SetActive(false);
    }

}
