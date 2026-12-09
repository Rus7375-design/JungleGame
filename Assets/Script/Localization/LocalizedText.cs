using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    public string key;
    TMP_Text label;

    void OnEnable()
    {
        if (label == null) label = GetComponent<TMP_Text>();
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        Apply();
    }

    void OnDisable() { LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged; }

    void OnLocaleChanged(Locale _) { Apply(); }

    void Apply()
    {
        if (!string.IsNullOrEmpty(key)) label.text = Loc.Get(key);
    }
}