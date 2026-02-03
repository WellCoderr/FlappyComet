using UnityEngine;
using UnityEditor;
using FlappyComet.Core.Data;
using System.IO;

public static class CreateGameConfigAsset
{
    public static string Execute()
    {
        // Create ScriptableObjects folder if it doesn't exist
        string folderPath = "Assets/ScriptableObjects";
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
        }

        // Create the GameConfig asset
        string assetPath = folderPath + "/GameConfig.asset";

        // Check if asset already exists
        var existing = AssetDatabase.LoadAssetAtPath<GameConfig>(assetPath);
        if (existing != null)
        {
            return $"GameConfig already exists at {assetPath}";
        }

        GameConfig config = ScriptableObject.CreateInstance<GameConfig>();
        AssetDatabase.CreateAsset(config, assetPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        return $"GameConfig created at {assetPath}";
    }
}
