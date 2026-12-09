using UnityEngine.Localization.Settings;

public static class Loc
{
    public const string Table = "UI";

    public static string Get(string key)
    {
        var init = LocalizationSettings.InitializationOperation;
        if (!init.IsDone) init.WaitForCompletion();
        return LocalizationSettings.StringDatabase.GetLocalizedString(Table, key);
    }
}