using UnityEngine;

public class Tutorial : MonoBehaviour
{

    public GameObject TutorialMenu;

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
        TutorialMenu.SetActive(false);
    }
}
