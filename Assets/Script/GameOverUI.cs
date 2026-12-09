using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instance { get; private set; }

    [SerializeField] GameObject panel;
    [SerializeField] Button extraLifeButton;

    Health player;

    void Awake() { Instance = this; panel.SetActive(false); }
    void OnDestroy() { if (Instance == this) Instance = null; }

    void Update()
    {
        if (panel.activeSelf)
            extraLifeButton.interactable = Ads.I != null && Ads.I.RewardedReady;
    }

    public void Show(Health h)
    {
        player = h;
        Time.timeScale = 0f;
        GameAudio.SetPaused(true);
        panel.SetActive(true);
    }

    public void OnExtraLife()
    {
        Ads.I.ShowRewarded(() =>
        {
            panel.SetActive(false);
            Time.timeScale = 1f;
            GameAudio.SetPaused(false);
            player.Revive();
        });
    }

    public void OnRestart()
    {
        Time.timeScale = 1f;
        GameAudio.SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnMenu()
    {
        Time.timeScale = 1f;
        GameAudio.SetPaused(false);
        SceneManager.LoadScene("MainMenu");
    }
}