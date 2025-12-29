#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityLevelEditor.Data;
using UnityLevelEditor.Databases;

namespace UnityLevelEditor.Editor
{
    /// <summary>
    /// Provides menu commands to create example/template assets for the Level Editor system.
    /// </summary>
    public static class ExampleAssetCreator
    {
        [MenuItem("Tools/Level Editor/Create Example Assets/Example Level Data", false, 300)]
        public static void CreateExampleLevelData()
        {
            var path = EditorUtility.SaveFilePanelInProject(
                "Save Example Level Data",
                "ExampleLevel",
                "asset",
                "Choose where to save the example level data");

            if (string.IsNullOrEmpty(path))
                return;

            var levelData = ScriptableObject.CreateInstance<LevelData>();
            
            // Metadata
            levelData.levelId = "example_level_01";
            levelData.levelName = "Example Level";
            levelData.description = "An example level demonstrating the Level Editor system";

            // Player Spawn
            levelData.playerSpawn = new PlayerSpawnData
            {
                hasCustomSpawn = true,
                spawnPosition = new Vector3(-15f, 2f, 0f),
                spawnRotation = Vector3.zero,
                facingRight = true,
                playerTag = "Player",
                playerObjectName = "Player"
            };

            // Camera Config - matches the Main Cinecamera setup
            levelData.cameraConfig = new CameraConfigData
            {
                useBounds = true,
                boundsMin = new Vector2(-30f, -15f),
                boundsMax = new Vector2(350f, 25f),
                setOrthographicSize = false,
                orthographicSize = 14.28f,
                followPlayer = true,
                cameraTag = "MainCamera",
                confinerObjectName = "Camera Confiner",
                confinerOffset = Vector2.zero
            };

            // Example prefab objects
            levelData.prefabObjects = new List<LevelObjectData>
            {
                // Enemy placements
                new LevelObjectData
                {
                    prefabId = "Enemy_Bug",
                    position = new Vector3(10f, 2f, 0f),
                    rotation = Vector3.zero,
                    scale = Vector3.one,
                    instanceName = "Bug_01",
                    activeOnSpawn = true
                },
                new LevelObjectData
                {
                    prefabId = "Enemy_Bug",
                    position = new Vector3(30f, 5f, 0f),
                    rotation = Vector3.zero,
                    scale = Vector3.one,
                    instanceName = "Bug_02",
                    activeOnSpawn = true
                },
                new LevelObjectData
                {
                    prefabId = "Enemy_Virus",
                    position = new Vector3(50f, 3f, 0f),
                    rotation = Vector3.zero,
                    scale = Vector3.one,
                    instanceName = "Virus_01",
                    activeOnSpawn = true
                },
                
                // Environment
                new LevelObjectData
                {
                    prefabId = "Checkpoint",
                    position = new Vector3(40f, 2f, 0f),
                    rotation = Vector3.zero,
                    scale = Vector3.one,
                    instanceName = "Checkpoint_01",
                    activeOnSpawn = true
                },
                new LevelObjectData
                {
                    prefabId = "Spikes",
                    position = new Vector3(20f, 0f, 0f),
                    rotation = Vector3.zero,
                    scale = Vector3.one,
                    instanceName = "Spikes_01",
                    activeOnSpawn = true
                },
                new LevelObjectData
                {
                    prefabId = "Fan",
                    position = new Vector3(60f, 2f, 0f),
                    rotation = Vector3.zero,
                    scale = Vector3.one,
                    instanceName = "Fan_01",
                    activeOnSpawn = true
                },
                
                // Level end
                new LevelObjectData
                {
                    prefabId = "FinishLevel",
                    position = new Vector3(100f, 2f, 0f),
                    rotation = Vector3.zero,
                    scale = Vector3.one,
                    instanceName = "LevelEnd",
                    activeOnSpawn = true
                }
            };

            // Empty tilemap layers (can be populated later)
            levelData.tilemapLayers = new List<TileLayerData>();

            AssetDatabase.CreateAsset(levelData, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[LevelEditor] Created example level data at: {path}");
            Selection.activeObject = levelData;
            EditorGUIUtility.PingObject(levelData);
        }

        [MenuItem("Tools/Level Editor/Create Example Assets/CTRL-V Prefab Database", false, 301)]
        public static void CreateCTRLVPrefabDatabase()
        {
            var path = EditorUtility.SaveFilePanelInProject(
                "Save Prefab Database",
                "CTRLV_PrefabDatabase",
                "asset",
                "Choose where to save the prefab database");

            if (string.IsNullOrEmpty(path))
                return;

            var database = ScriptableObject.CreateInstance<PrefabDatabase>();

            // Define expected prefabs with their paths
            var prefabPaths = new Dictionary<string, string>
            {
                // Player
                { "Player", "Assets/Prefabs/Player.prefab" },
                
                // Enemies
                { "Enemy_Bug", "Assets/Prefabs/Enemy/Enemy_Bug.prefab" },
                { "Enemy_DeadPixel", "Assets/Prefabs/Enemy/Enemy_DeadPixel.prefab" },
                { "Enemy_Virus", "Assets/Prefabs/Enemy/Enemy_Virus.prefab" },
                { "ListEnemy", "Assets/Prefabs/Enemy/ListEnemy.prefab" },
                { "Projectile", "Assets/Prefabs/Enemy/Projectile.prefab" },
                { "Trojan", "Assets/Prefabs/Enemy/Trojan.prefab" },
                
                // Environment
                { "Capacitor", "Assets/Prefabs/Environment/Capacitor.prefab" },
                { "Checkpoint", "Assets/Prefabs/Environment/Checkpoint.prefab" },
                { "FallingPlatform", "Assets/Prefabs/Environment/FallingPlatform.prefab" },
                { "Fan", "Assets/Prefabs/Environment/Fan.prefab" },
                { "FinishLevel", "Assets/Prefabs/Environment/FinishLevel.prefab" },
                { "Firewall", "Assets/Prefabs/Environment/firewall.prefab" },
                { "Laser", "Assets/Prefabs/Environment/Laser.prefab" },
                { "NoPasteZone", "Assets/Prefabs/Environment/NoPasteZone.prefab" },
                { "ResetClipboardWall", "Assets/Prefabs/Environment/ResetClipboardWall.prefab" },
                { "Spikes", "Assets/Prefabs/Environment/Spikes.prefab" },
                { "Rope", "Assets/Prefabs/Environment/Rope/Rope.prefab" },
                
                // Effects
                { "Explosion", "Assets/Prefabs/Effects/Explosion.prefab" },
                
                // Temp/Props
                { "BoxBlue", "Assets/Prefabs/Temp/Box blue.prefab" },
                { "BoxRed", "Assets/Prefabs/Temp/Box red.prefab" },
                
                // Camera (if needed to spawn)
                { "MainCinecamera", "Assets/Prefabs/Camera/Main Cinecamera.prefab" },
                { "MainCamera", "Assets/Prefabs/Camera/Main Camera.prefab" },
                
                // Tilemaps
                { "BackgroundTilemap", "Assets/Prefabs/Tilemap/BackgroundTilemap.prefab" },
                { "LevelTilemap", "Assets/Prefabs/Tilemap/LevelTilemap.prefab" }
            };

            int foundCount = 0;
            int missingCount = 0;

            foreach (var kvp in prefabPaths)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(kvp.Value);
                if (prefab != null)
                {
                    // Determine category from path
                    var category = GetCategoryFromPrefabPath(kvp.Value);
                    database.AddEntry(kvp.Key, prefab, category);
                    foundCount++;
                }
                else
                {
                    Debug.LogWarning($"[LevelEditor] Prefab not found at: {kvp.Value}");
                    missingCount++;
                }
            }

            AssetDatabase.CreateAsset(database, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[LevelEditor] Created prefab database with {foundCount} entries ({missingCount} not found) at: {path}");
            
            if (missingCount > 0)
            {
                EditorUtility.DisplayDialog("Database Created",
                    $"Created database with {foundCount} prefabs.\n\n" +
                    $"{missingCount} prefabs were not found at their expected paths. " +
                    "Check the console for details.",
                    "OK");
            }

            Selection.activeObject = database;
            EditorGUIUtility.PingObject(database);
        }

        private static string GetCategoryFromPrefabPath(string path)
        {
            if (path.Contains("/Enemy/")) return "Enemy";
            if (path.Contains("/Environment/")) return "Environment";
            if (path.Contains("/Effects/")) return "Effects";
            if (path.Contains("/Camera/")) return "Camera";
            if (path.Contains("/Tilemap/")) return "Tilemap";
            if (path.Contains("/Temp/")) return "Props";
            return "Uncategorized";
        }

        [MenuItem("Tools/Level Editor/Create Example Assets/Empty Level Template", false, 302)]
        public static void CreateEmptyLevelTemplate()
        {
            var path = EditorUtility.SaveFilePanelInProject(
                "Save Level Template",
                "LevelTemplate",
                "asset",
                "Choose where to save the level template");

            if (string.IsNullOrEmpty(path))
                return;

            var levelData = ScriptableObject.CreateInstance<LevelData>();
            
            levelData.levelId = "new_level";
            levelData.levelName = "New Level";
            levelData.description = "";

            levelData.playerSpawn = new PlayerSpawnData
            {
                hasCustomSpawn = true,
                spawnPosition = Vector3.zero,
                facingRight = true,
                playerTag = "Player",
                playerObjectName = "Player"
            };

            levelData.cameraConfig = new CameraConfigData
            {
                useBounds = true,
                boundsMin = new Vector2(-50, -20),
                boundsMax = new Vector2(200, 30),
                followPlayer = true,
                cameraTag = "MainCamera",
                confinerObjectName = "Camera Confiner"
            };

            levelData.prefabObjects = new List<LevelObjectData>();
            levelData.tilemapLayers = new List<TileLayerData>();

            AssetDatabase.CreateAsset(levelData, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[LevelEditor] Created empty level template at: {path}");
            Selection.activeObject = levelData;
        }
    }
}
#endif
