using UnityEngine;

public class SettingsMenu : MonoBehaviour
{
    public GameObject settingsMenu;
    public void BackButton()
    {
        settingsMenu.SetActive(false);
    }

}
