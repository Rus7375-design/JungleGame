using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LocalizeTool
{
    static readonly Dictionary<string, string> Map = new Dictionary<string, string>
    {
        { "Play", "play" }, { "Settings", "settings" }, { "Quit", "quit" }, { "Jungle", "title" },
        { "Music", "music" }, { "SFX", "sfx" }, { "Reset progress", "reset" }, { "Back", "back" },
        { "Cancel", "cancel" }, { "Delete all progress and settings?", "confirm_reset" },
        { "Yes, reset", "yes_reset" }, { "PAUSED", "paused" }, { "Resume", "resume" },
        { "Menu", "menu" }, { "Restart", "restart" }, { "You win!", "win" },
        { "GAME OVER", "game_over" }, { "+1 life (ad)", "extra_life" }, { "Privacy policy", "privacy" },
    };

    [MenuItem("Tools/Localize/2. Bind texts in all scenes and prefabs")]
    static void BindAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string startScene = SceneManager.GetActiveScene().path;
        int bound = 0;
        List<string> skipped = new List<string>();

        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            int c = Process(root.GetComponentsInChildren<TMP_Text>(true), false, skipped);
            if (c > 0) PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
            bound += c;
        }

        foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
        {
            if (!s.enabled) continue;
            Scene scene = EditorSceneManager.OpenScene(s.path, OpenSceneMode.Single);
            int c = Process(Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None),
                            true, skipped);
            if (c > 0) EditorSceneManager.SaveScene(scene);
            bound += c;
        }

        if (!string.IsNullOrEmpty(startScene)) EditorSceneManager.OpenScene(startScene);
        Debug.Log("Localize: bound " + bound + " texts. Not bound: " + string.Join(" | ", skipped));
    }

    static int Process(TMP_Text[] texts, bool skipPrefabInstances, List<string> skipped)
    {
        int n = 0;
        foreach (TMP_Text t in texts)
        {
            if (skipPrefabInstances && PrefabUtility.IsPartOfPrefabInstance(t)) continue;
            if (t.GetComponent<LocalizedText>() != null) continue;

            if (Map.TryGetValue(t.text.Trim(), out string key))
            {
                t.gameObject.AddComponent<LocalizedText>().key = key;
                n++;
            }
            else skipped.Add(t.name + "=" + t.text);
        }
        return n;
    }
}