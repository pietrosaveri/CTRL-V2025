#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.Tilemaps;
using UnityLevelEditor.Databases;

namespace UnityLevelEditor.Editor
{
    /// <summary>
    /// Helper to quickly create TileDatabase from tile palettes/assets.
    /// </summary>
    public static class TileDatabaseCreator
    {
        [MenuItem("Tools/Level Editor/Create Example Assets/Boot Tile Database", false, 303)]
        public static void CreateBootTileDatabase()
        {
            var path = EditorUtility.SaveFilePanelInProject(
                "Save Boot Tile Database",
                "BootTileDatabase",
                "asset",
                "Choose where to save the Boot tile database");

            if (string.IsNullOrEmpty(path))
                return;

            var database = ScriptableObject.CreateInstance<TileDatabase>();

            // Try to find Boot tiles in the project
            var tilePaths = new System.Collections.Generic.Dictionary<string, string>
            {
                { "boot_tile", "Assets/Sprites/Tiles/Boot.asset" },
                { "boot_bg", "Assets/Sprites/Tiles/Boot_bg.asset" },
            };

            // Also search for tiles by type
            var guids = AssetDatabase.FindAssets("t:Tile", new[] { "Assets/Sprites/Tiles" });
            
            int foundCount = 0;
            int missingCount = 0;

            // Add known tiles
            foreach (var kvp in tilePaths)
            {
                var tile = AssetDatabase.LoadAssetAtPath<TileBase>(kvp.Value);
                if (tile != null)
                {
                    database.AddEntry(kvp.Key, tile, "Boot");
                    foundCount++;
                }
                else
                {
                    Debug.LogWarning($"[TileDatabaseCreator] Tile not found at: {kvp.Value}");
                    missingCount++;
                }
            }

            // Scan for additional tiles
            foreach (var guid in guids)
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(guid);
                var tile = AssetDatabase.LoadAssetAtPath<TileBase>(assetPath);
                
                if (tile != null)
                {
                    var tileName = tile.name.ToLower();
                    
                    // Skip if already added
                    if (database.HasTile(tileName))
                        continue;
                    
                    // Determine category
                    string category = "Unknown";
                    if (assetPath.Contains("Boot") || tileName.Contains("boot"))
                        category = "Boot";
                    else if (assetPath.Contains("FileSys") || tileName.Contains("filesys"))
                        category = "FileSystem";
                    
                    database.AddEntry(tileName, tile, category);
                    foundCount++;
                    Debug.Log($"[TileDatabaseCreator] Found tile: {tileName} at {assetPath}");
                }
            }

            AssetDatabase.CreateAsset(database, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[TileDatabaseCreator] Created tile database with {foundCount} tiles at: {path}");
            
            if (missingCount > 0)
            {
                EditorUtility.DisplayDialog("Tile Database Created",
                    $"Created database with {foundCount} tiles.\n\n" +
                    $"{missingCount} expected tiles were not found.\n\n" +
                    "You can manually add more tiles in the Inspector.",
                    "OK");
            }
            else
            {
                EditorUtility.DisplayDialog("Tile Database Created",
                    $"Successfully created tile database with {foundCount} tiles!\n\n" +
                    "You can now use this in the Level Builder.",
                    "OK");
            }

            Selection.activeObject = database;
            EditorGUIUtility.PingObject(database);
        }

        [MenuItem("Tools/Level Editor/Create Example Assets/Scan All Tiles", false, 304)]
        public static void ScanAllTiles()
        {
            // Find all tiles in the project
            var guids = AssetDatabase.FindAssets("t:Tile t:RuleTile");
            
            Debug.Log($"[TileDatabaseCreator] Found {guids.Length} tile assets:");
            
            foreach (var guid in guids)
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(guid);
                var tile = AssetDatabase.LoadAssetAtPath<TileBase>(assetPath);
                
                if (tile != null)
                {
                    Debug.Log($"  - {tile.name} ({tile.GetType().Name}) at {assetPath}");
                }
            }
            
            EditorUtility.DisplayDialog("Tile Scan Complete",
                $"Found {guids.Length} tile assets.\nCheck the console for details.",
                "OK");
        }
    }
}
#endif
