using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public static class AssetLoader
{
    public static List<T> LoadAllAssetsOfType<T>(string folderPath) where T : ScriptableObject
    {
        List<T> assets = new List<T>();

        // Get the asset GUIDs in the folder
        string[] assetGUIDs = AssetDatabase.FindAssets($"t:{typeof(T).Name}", new[] { folderPath });

        foreach (string guid in assetGUIDs)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            T asset = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            if (asset != null)
            {
                assets.Add(asset);
            }
        }

        return assets;
    }
}