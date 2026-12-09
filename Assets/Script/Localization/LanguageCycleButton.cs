using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class LanguageCycleButton : MonoBehaviour
{
    [SerializeField] TMP_Text label;

    static readonly string[] Codes = { "en", "ru", "kk" };
    static readonly string[] Names = { "English", "Русский", "Қазақша" };

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Next);
    }

    void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        UpdateLabel();
    }

    void OnDisable() { LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged; }

    void OnLocaleChanged(Locale _) { UpdateLabel(); }

    int CurrentIndex()
    {
        Locale loc = LocalizationSettings.SelectedLocale;
        if (loc == null) return 0;
        string c = loc.Identifier.Code;
        for (int i = 0; i < Codes.Length; i++)
            if (c == Codes[i] || c.StartsWith(Codes[i] + "-")) return i;
        return 0;
    }

    void Next()
    {
        int next = (CurrentIndex() + 1) % Codes.Length;
        LanguageSettings.Choose(Codes[next]);
    }

    void UpdateLabel()
    {
        if (label != null) label.text = Names[CurrentIndex()];
    }
}