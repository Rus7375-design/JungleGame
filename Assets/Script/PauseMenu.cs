using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static bool Paused;         
    public GameObject pausePanel;

    void Start()
    {
        Paused = false;             
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        GameAudio.SetPaused(false);
    }

    public void Pause()
    {
        Paused = true;                  
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        GameAudio.SetPaused(true);
    }

    public void Resume()
    {
        Paused = false;                 
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        GameAudio.SetPaused(false);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        GameAudio.SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Menu()
    {
        Time.timeScale = 1f;
        GameAudio.SetPaused(false);
        SceneManager.LoadScene("MainMenu");
    }
}