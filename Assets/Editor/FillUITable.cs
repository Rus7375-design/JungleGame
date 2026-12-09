using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization.Tables;

public static class FillUITable
{
    static readonly string[][] Rows =
    {
        new[] { "play",          "Play",                                  "Играть",                                "Ойнау" },
        new[] { "settings",      "Settings",                              "Настройки",                             "Баптаулар" },
        new[] { "quit",          "Quit",                                  "Выход",                                 "Шығу" },
        new[] { "title",         "Jungle",                                "Джунгли",                               "Джунгли" },
        new[] { "music",         "Music",                                 "Музыка",                                "Музыка" },
        new[] { "sfx",           "SFX",                                   "Звуки",                                 "Дыбыстар" },
        new[] { "reset",         "Reset progress",                        "Сбросить прогресс",                     "Прогресті жою" },
        new[] { "back",          "Back",                                  "Назад",                                 "Артқа" },
        new[] { "cancel",        "Cancel",                                "Отмена",                                "Бас тарту" },
        new[] { "confirm_reset", "Delete all progress and settings?",     "Удалить весь прогресс и настройки?",    "Барлық прогресс пен баптауларды жою керек пе?" },
        new[] { "yes_reset",     "Yes, reset",                            "Да, сбросить",                          "Иә, жою" },
        new[] { "paused",        "PAUSED",                                "ПАУЗА",                                 "Үзіліс" },
        new[] { "resume",        "Resume",                                "Продолжить",                            "Жалғастыру" },
        new[] { "menu",          "Menu",                                  "Меню",                                  "Мәзір" },
        new[] { "restart",       "Restart",                               "Заново",                                "Қайта бастау" },
        new[] { "win",           "You win!",                              "Вы победили!",                          "Сіз жеңдіңіз!" },
        new[] { "coins",         "Coins:",                                "Монеты:",                               "Тиындар:" },
        new[] { "boss",          "Defeat the boss!",                      "Победи босса!",                         "Босты жең!" },
        new[] { "best_score",    "Best score:",                           "Лучший счёт:",                          "Үздік ұпай:" },
        new[] { "level",         "Level",                                 "Уровень",                               "Деңгей" },
        new[] { "game_over",     "GAME OVER",                             "ИГРА ОКОНЧЕНА",                         "ОЙЫН АЯҚТАЛДЫ" },
        new[] { "extra_life",    "+1 life (ad)",                          "+1 жизнь (реклама)",                    "+1 өмір (жарнама)" },
        new[] { "privacy",       "Privacy policy",                        "Политика конфиденциальности",           "Құпиялылық саясаты" },
    };

    [MenuItem("Tools/Localize/1. Fill UI table")]
    static void Fill()
    {
        StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection("UI");
        if (collection == null) { Debug.LogError("Table collection 'UI' not found"); return; }

        StringTable en = Find(collection, "en");
        StringTable ru = Find(collection, "ru");
        StringTable kk = Find(collection, "kk");

        if (en == null || ru == null || kk == null)
        {
            var codes = new System.Collections.Generic.List<string>();
            foreach (StringTable t in collection.StringTables) codes.Add(t.LocaleIdentifier.Code);
            Debug.LogError("Missing table. en=" + (en != null) + " ru=" + (ru != null) + " kk=" + (kk != null)
                        + ". Tables in UI: " + string.Join(", ", codes));
            return;
        }

    foreach (string[] r in Rows)
    {
        Set(en, r[0], r[1]);
        Set(ru, r[0], r[2]);
        Set(kk, r[0], r[3]);
    }

    EditorUtility.SetDirty(en);
    EditorUtility.SetDirty(ru);
    EditorUtility.SetDirty(kk);
    EditorUtility.SetDirty(collection.SharedData);
    AssetDatabase.SaveAssets();
    Debug.Log("UI table filled: " + Rows.Length + " keys");
}

static StringTable Find(StringTableCollection c, string lang)
{
    foreach (StringTable t in c.StringTables)
        if (t.LocaleIdentifier.Code.StartsWith(lang)) return t;
    return null;
}

    static void Set(StringTable table, string key, string value)
    {
        StringTableEntry e = table.GetEntry(key);
        if (e != null) e.Value = value;
        else table.AddEntry(key, value);
    }
}