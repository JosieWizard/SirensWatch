using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameRunner : MonoBehaviour
{
    public Timer timer;
    public OrderManager om;

    public GameObject winScreen;
    public TextMeshProUGUI winText;
    public Image bg;

    public AudioSource bgMusic;
    public AudioClip endMusic;

    private bool gameEnd;

    void Update()
    {
        if(!timer.timerIsRunning && !gameEnd)
        {
            EndGame();
        }
    }

    public void EndGame()
    {
        gameEnd = true;
        bgMusic.clip = endMusic;
        bgMusic.loop = true;
        bgMusic.Play();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0;
        
        winScreen.SetActive(true);
        if(om.getCurrentScore() >= 1000)
        {
            winText.SetText("You Win!");
            bg.color = new Color32(81, 113, 86, 248);
        } 
        else
        {
            winText.SetText("You Lose...");
            bg.color = new Color32(113, 81, 86, 248);
        }
    }

    public void OnAgain()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
    }

    public void onMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Main Menu");
    } 
}
