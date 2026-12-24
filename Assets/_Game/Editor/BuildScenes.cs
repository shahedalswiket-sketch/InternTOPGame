using System.Collections.Generic;
using System.IO;
using UnityEditor;

// adds the game scenes to Build Settings if they are missing
[InitializeOnLoad]
public static class BuildScenes
{
    private static readonly string[] Folders = { "Assets/_Game/Scenes", "Assets/Run The Game", "Assets/_Game/Versions" };

    static BuildScenes()
    {
        EditorApplication.delayCall += AddMissing;
    }

    public static void AddMissing()
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        int before = scenes.Count;
        foreach (string folder in Folders)
        {
            if (!Directory.Exists(folder)) continue;
            foreach (string file in Directory.GetFiles(folder, "*.unity", SearchOption.AllDirectories))
            {
                string path = file.Replace('\\', '/');
                if (path.Contains("/AssetShowcase/")) continue;
                if (!scenes.Exists(s => s.path == path)) scenes.Add(new EditorBuildSettingsScene(path, true));
            }
        }
        if (scenes.Count != before) EditorBuildSettings.scenes = scenes.ToArray();
    }
}
