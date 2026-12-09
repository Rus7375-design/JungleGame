using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using TMPro;

public class HUD : MonoBehaviour
{
    public Health health;
    public Image[] hearts;
    public TMP_Text coinText;
    public TMP_Text timerText;

    string coinsLabel, bossLabel;

    void Start()
    {
        RefreshLabels();
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    }

    void OnDestroy() { LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged; }

    void OnLocaleChanged(Locale _) { RefreshLabels(); }

    void RefreshLabels()
    {
        coinsLabel = Loc.Get("coins");
        bossLabel = Loc.Get("boss");
    }

    void Update()
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].enabled = i < health.hp;

        LevelData level = LevelLoader.Instance.Data;

        coinText.text = level.coinsRequired > 0
            ? coinsLabel + " " + GameState.LevelCoins + " / " + level.coinsRequired
            : bossLabel;

        if (timerText != null)
        {
            int sec = Mathf.CeilToInt(LevelLoader.Instance.TimeLeft);
            timerText.text = (sec / 60) + ":" + (sec % 60).ToString("00");
        }
    }
}