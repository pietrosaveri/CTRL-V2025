#if UNITY_EDITOR
using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityLevelEditor.Data;

namespace UnityLevelEditor.Editor
{
    /// <summary>
    /// Utilities for importing and exporting level data to/from JSON.
    /// Provides menu commands and helper methods for data serialization.
    /// </summary>
    public static class LevelDataJsonUtility
    {
        /// <summary>
        /// JSON-serializable wrapper for LevelData.
        /// This allows exporting level data to external tools and version control.
        /// </summary>
        [Serializable]
        public class LevelDataJson
        {
            public string levelId;
            public string levelName;
            public string description;
            public PlayerSpawnJson playerSpawn;
            public CameraConfigJson cameraConfig;
            public List<TileLayerJson> tilemapLayers;
            public List<LevelObjectJson> prefabObjects;
        }

        [Serializable]
        public class PlayerSpawnJson
        {
            public bool hasCustomSpawn;
            public float[] spawnPosition;
            public float[] spawnRotation;
            public bool facingRight;
            public string playerTag;
            public string playerObjectName;
        }

        [Serializable]
        public class CameraConfigJson
        {
            public bool useBounds;
            public float[] boundsMin;
            public float[] boundsMax;
            public bool setOrthographicSize;
            public float orthographicSize;
            public bool followPlayer;
            public string cameraTag;
            public string confinerObjectName;
        }

        [Serializable]
        public class TileLayerJson
        {
            public string tilemapId;
            public string displayName;
            public string sortingLayerName;
            public int sortingOrder;
            public List<TilePlacementJson> tiles;
        }

        [Serializable]
        public class TilePlacementJson
        {
            public string tileId;
            public int[] position;
            public float[] color;
        }

        [Serializable]
        public class LevelObjectJson
        {
            public string prefabId;
            public float[] position;
            public float[] rotation;
            public float[] scale;
            public string instanceName;
            public bool activeOnSpawn;
            public Dictionary<string, string> customParameters;
        }

        #region Menu Commands

        [MenuItem("Tools/Level Editor/Export Level to JSON", false, 200)]
        public static void ExportSelectedLevelToJson()
        {
            var levelData = Selection.activeObject as LevelData;
            if (levelData == null)
            {
                EditorUtility.DisplayDialog("Export Error", 
                    "Please select a LevelData asset to export.", "OK");
                return;
            }

            var path = EditorUtility.SaveFilePanel(
                "Export Level Data",
                Application.dataPath,
                levelData.levelId + ".json",
                "json");

            if (string.IsNullOrEmpty(path))
                return;

            try
            {
                var json = ExportToJson(levelData);
                File.WriteAllText(path, json);
                Debug.Log($"[LevelDataJson] Exported level to: {path}");
                EditorUtility.DisplayDialog("Export Complete", 
                    $"Level '{levelData.levelId}' exported successfully.", "OK");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[LevelDataJson] Export failed: {ex}");
                EditorUtility.DisplayDialog("Export Error", ex.Message, "OK");
            }
        }

        [MenuItem("Tools/Level Editor/Import Level from JSON", false, 201)]
        public static void ImportLevelFromJson()
        {
            var path = EditorUtility.OpenFilePanel(
                "Import Level Data",
                Application.dataPath,
                "json");

            if (string.IsNullOrEmpty(path))
                return;

            try
            {
                var json = File.ReadAllText(path);
                var levelData = ImportFromJson(json);

                // Create asset
                var savePath = EditorUtility.SaveFilePanelInProject(
                    "Save Level Data",
                    Path.GetFileNameWithoutExtension(path),
                    "asset",
                    "Save the imported level data");

                if (string.IsNullOrEmpty(savePath))
                    return;

                AssetDatabase.CreateAsset(levelData, savePath);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                Debug.Log($"[LevelDataJson] Imported level from: {path}");
                EditorUtility.DisplayDialog("Import Complete", 
                    $"Level '{levelData.levelId}' imported successfully.", "OK");

                Selection.activeObject = levelData;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[LevelDataJson] Import failed: {ex}");
                EditorUtility.DisplayDialog("Import Error", ex.Message, "OK");
            }
        }

        [MenuItem("Tools/Level Editor/Export Level to JSON", true)]
        public static bool ValidateExportSelected()
        {
            return Selection.activeObject is LevelData;
        }

        #endregion

        #region Conversion Methods

        /// <summary>
        /// Exports a LevelData asset to JSON string.
        /// </summary>
        public static string ExportToJson(LevelData levelData, bool prettyPrint = true)
        {
            var jsonData = new LevelDataJson
            {
                levelId = levelData.levelId,
                levelName = levelData.levelName,
                description = levelData.description
            };

            // Player spawn
            if (levelData.playerSpawn != null)
            {
                jsonData.playerSpawn = new PlayerSpawnJson
                {
                    hasCustomSpawn = levelData.playerSpawn.hasCustomSpawn,
                    spawnPosition = VectorToArray(levelData.playerSpawn.spawnPosition),
                    spawnRotation = VectorToArray(levelData.playerSpawn.spawnRotation),
                    facingRight = levelData.playerSpawn.facingRight,
                    playerTag = levelData.playerSpawn.playerTag,
                    playerObjectName = levelData.playerSpawn.playerObjectName
                };
            }

            // Camera config
            if (levelData.cameraConfig != null)
            {
                jsonData.cameraConfig = new CameraConfigJson
                {
                    useBounds = levelData.cameraConfig.useBounds,
                    boundsMin = VectorToArray2D(levelData.cameraConfig.boundsMin),
                    boundsMax = VectorToArray2D(levelData.cameraConfig.boundsMax),
                    setOrthographicSize = levelData.cameraConfig.setOrthographicSize,
                    orthographicSize = levelData.cameraConfig.orthographicSize,
                    followPlayer = levelData.cameraConfig.followPlayer,
                    cameraTag = levelData.cameraConfig.cameraTag,
                    confinerObjectName = levelData.cameraConfig.confinerObjectName
                };
            }

            // Tilemap layers
            if (levelData.tilemapLayers != null)
            {
                jsonData.tilemapLayers = new List<TileLayerJson>();
                foreach (var layer in levelData.tilemapLayers)
                {
                    var layerJson = new TileLayerJson
                    {
                        tilemapId = layer.tilemapId,
                        displayName = layer.displayName,
                        sortingLayerName = layer.sortingLayerName,
                        sortingOrder = layer.sortingOrder,
                        tiles = new List<TilePlacementJson>()
                    };

                    foreach (var tile in layer.tiles)
                    {
                        layerJson.tiles.Add(new TilePlacementJson
                        {
                            tileId = tile.tileId,
                            position = new[] { tile.position.x, tile.position.y, tile.position.z },
                            color = new[] { tile.color.r, tile.color.g, tile.color.b, tile.color.a }
                        });
                    }

                    jsonData.tilemapLayers.Add(layerJson);
                }
            }

            // Prefab objects
            if (levelData.prefabObjects != null)
            {
                jsonData.prefabObjects = new List<LevelObjectJson>();
                foreach (var obj in levelData.prefabObjects)
                {
                    var objJson = new LevelObjectJson
                    {
                        prefabId = obj.prefabId,
                        position = VectorToArray(obj.position),
                        rotation = VectorToArray(obj.rotation),
                        scale = VectorToArray(obj.scale),
                        instanceName = obj.instanceName,
                        activeOnSpawn = obj.activeOnSpawn,
                        customParameters = new Dictionary<string, string>()
                    };

                    foreach (var param in obj.customParameters)
                    {
                        objJson.customParameters[param.key] = param.value;
                    }

                    jsonData.prefabObjects.Add(objJson);
                }
            }

            return JsonUtility.ToJson(jsonData, prettyPrint);
        }

        /// <summary>
        /// Imports a LevelData from JSON string.
        /// </summary>
        public static LevelData ImportFromJson(string json)
        {
            var jsonData = JsonUtility.FromJson<LevelDataJson>(json);
            var levelData = ScriptableObject.CreateInstance<LevelData>();

            levelData.levelId = jsonData.levelId;
            levelData.levelName = jsonData.levelName;
            levelData.description = jsonData.description;

            // Player spawn
            if (jsonData.playerSpawn != null)
            {
                levelData.playerSpawn = new PlayerSpawnData
                {
                    hasCustomSpawn = jsonData.playerSpawn.hasCustomSpawn,
                    spawnPosition = ArrayToVector3(jsonData.playerSpawn.spawnPosition),
                    spawnRotation = ArrayToVector3(jsonData.playerSpawn.spawnRotation),
                    facingRight = jsonData.playerSpawn.facingRight,
                    playerTag = jsonData.playerSpawn.playerTag ?? "Player",
                    playerObjectName = jsonData.playerSpawn.playerObjectName ?? "Player"
                };
            }

            // Camera config
            if (jsonData.cameraConfig != null)
            {
                levelData.cameraConfig = new CameraConfigData
                {
                    useBounds = jsonData.cameraConfig.useBounds,
                    boundsMin = ArrayToVector2(jsonData.cameraConfig.boundsMin),
                    boundsMax = ArrayToVector2(jsonData.cameraConfig.boundsMax),
                    setOrthographicSize = jsonData.cameraConfig.setOrthographicSize,
                    orthographicSize = jsonData.cameraConfig.orthographicSize,
                    followPlayer = jsonData.cameraConfig.followPlayer,
                    cameraTag = jsonData.cameraConfig.cameraTag ?? "MainCamera",
                    confinerObjectName = jsonData.cameraConfig.confinerObjectName ?? "Camera Confiner"
                };
            }

            // Tilemap layers
            levelData.tilemapLayers = new List<TileLayerData>();
            if (jsonData.tilemapLayers != null)
            {
                foreach (var layerJson in jsonData.tilemapLayers)
                {
                    var layer = new TileLayerData
                    {
                        tilemapId = layerJson.tilemapId,
                        displayName = layerJson.displayName,
                        sortingLayerName = layerJson.sortingLayerName ?? "Default",
                        sortingOrder = layerJson.sortingOrder,
                        tiles = new List<TilePlacementData>()
                    };

                    if (layerJson.tiles != null)
                    {
                        foreach (var tileJson in layerJson.tiles)
                        {
                            layer.tiles.Add(new TilePlacementData
                            {
                                tileId = tileJson.tileId,
                                position = new Vector3Int(
                                    tileJson.position[0],
                                    tileJson.position[1],
                                    tileJson.position.Length > 2 ? tileJson.position[2] : 0),
                                color = tileJson.color != null && tileJson.color.Length >= 4
                                    ? new Color(tileJson.color[0], tileJson.color[1], tileJson.color[2], tileJson.color[3])
                                    : Color.white
                            });
                        }
                    }

                    levelData.tilemapLayers.Add(layer);
                }
            }

            // Prefab objects
            levelData.prefabObjects = new List<LevelObjectData>();
            if (jsonData.prefabObjects != null)
            {
                foreach (var objJson in jsonData.prefabObjects)
                {
                    var obj = new LevelObjectData
                    {
                        prefabId = objJson.prefabId,
                        position = ArrayToVector3(objJson.position),
                        rotation = ArrayToVector3(objJson.rotation),
                        scale = objJson.scale != null ? ArrayToVector3(objJson.scale) : Vector3.one,
                        instanceName = objJson.instanceName,
                        activeOnSpawn = objJson.activeOnSpawn,
                        customParameters = new List<CustomParameter>()
                    };

                    if (objJson.customParameters != null)
                    {
                        foreach (var kvp in objJson.customParameters)
                        {
                            obj.customParameters.Add(new CustomParameter { key = kvp.Key, value = kvp.Value });
                        }
                    }

                    levelData.prefabObjects.Add(obj);
                }
            }

            return levelData;
        }

        #endregion

        #region Helper Methods

        private static float[] VectorToArray(Vector3 v)
        {
            return new[] { v.x, v.y, v.z };
        }

        private static float[] VectorToArray2D(Vector2 v)
        {
            return new[] { v.x, v.y };
        }

        private static Vector3 ArrayToVector3(float[] arr)
        {
            if (arr == null || arr.Length < 3)
                return Vector3.zero;
            return new Vector3(arr[0], arr[1], arr[2]);
        }

        private static Vector2 ArrayToVector2(float[] arr)
        {
            if (arr == null || arr.Length < 2)
                return Vector2.zero;
            return new Vector2(arr[0], arr[1]);
        }

        #endregion
    }
}
#endif
