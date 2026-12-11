using UnityEngine;

public class Tutorial : MonoBehaviour
{

    public GameObject TutorialMenu;
    public AudioSource bgMusic;

    void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0;
    }

    public void OnBegin()
    {
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        bgMusic.Play();
        TutorialMenu.SetActive(false);
    }
}
