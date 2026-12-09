using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LanguageSettings : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        GameObject go = new GameObject("LanguageSettings");
        DontDestroyOnLoad(go);
        go.AddComponent<LanguageSettings>();
    }

    IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;
        Select(SaveManager.Instance.Data.lang);
    }

    public static void Choose(string code)
    {
        Select(code);
        SaveManager.Instance.Data.lang = code;
        SaveManager.Instance.Save();
    }

    static void Select(string code)
    {
        if (string.IsNullOrEmpty(code)) return;
        foreach (var locale in LocalizationSettings.AvailableLocales.Locales)
        {
            string c = locale.Identifier.Code;
            if (c == code || c.StartsWith(code + "-"))
            {
                LocalizationSettings.SelectedLocale = locale;
                return;
            }
        }
    }
}