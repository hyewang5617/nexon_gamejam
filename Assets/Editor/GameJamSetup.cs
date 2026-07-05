using UnityEditor;
using UnityEngine;

public static class GameJamSetup
{
    [MenuItem("GameJam/Setup Full Project")]
    public static void SetupAll()
    {
        var stages = GameJamAssetBuilder.BuildAll();
        var uiPrefabs = GameJamUIPrefabBuilder.BuildAll();
        GameJamSceneBuilder.BuildScenes(stages, uiPrefabs);
        AssetDatabase.SaveAssets();
        Debug.Log("GameJam setup complete: data assets, prefabs, and scenes generated.");
    }
}
