using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityLevelEditor.Data
{
    /// <summary>
    /// Main ScriptableObject that defines a complete level.
    /// Contains all data needed to reconstruct a level: player spawn, camera config,
    /// tilemap layers, and prefab placements.
    /// </summary>
    [CreateAssetMenu(fileName = "NewLevelData", menuName = "Level Editor/Level Data", order = 0)]
    public class LevelData : ScriptableObject
    {
        [Header("Level Metadata")]
        [Tooltip("Unique identifier for this level")]
        public string levelId;
        
        [Tooltip("Display name of the level")]
        public string levelName;
        
        [TextArea(2, 4)]
        [Tooltip("Optional description of the level")]
        public string description;

        [Header("Player Configuration")]
        [Tooltip("Player spawn settings")]
        public PlayerSpawnData playerSpawn;

        [Header("Camera Configuration")]
        [Tooltip("Camera bounds and settings")]
        public CameraConfigData cameraConfig;

        [Header("Tilemap Layers")]
        [Tooltip("List of tilemap layers to build")]
        public List<TileLayerData> tilemapLayers = new List<TileLayerData>();

        [Header("Auto-Generated Platforms")]
        [Tooltip("Platform definitions that will be automatically tiled")]
        public List<PlatformData> platforms = new List<PlatformData>();

        [Header("Prefab Objects")]
        [Tooltip("All prefab instances to spawn in this level")]
        public List<LevelObjectData> prefabObjects = new List<LevelObjectData>();

        /// <summary>
        /// Validates the level data and returns a list of issues found.
        /// </summary>
        public List<string> Validate()
        {
            var issues = new List<string>();

            if (string.IsNullOrEmpty(levelId))
                issues.Add("Level ID is empty");

            if (playerSpawn == null || !playerSpawn.hasCustomSpawn)
            {
                // This is okay - player might already be positioned
            }

            if (cameraConfig != null && cameraConfig.useBounds)
            {
                if (cameraConfig.boundsMin.x >= cameraConfig.boundsMax.x)
                    issues.Add("Camera bounds: minX >= maxX");
                if (cameraConfig.boundsMin.y >= cameraConfig.boundsMax.y)
                    issues.Add("Camera bounds: minY >= maxY");
            }

            foreach (var obj in prefabObjects)
            {
                if (string.IsNullOrEmpty(obj.prefabId))
                    issues.Add($"Prefab object at {obj.position} has no prefab ID");
            }

            foreach (var layer in tilemapLayers)
            {
                if (string.IsNullOrEmpty(layer.tilemapId))
                    issues.Add($"Tilemap layer has no ID");
                
                foreach (var tile in layer.tiles)
                {
                    if (string.IsNullOrEmpty(tile.tileId))
                        issues.Add($"Tile at {tile.position} in layer '{layer.tilemapId}' has no tile ID");
                }
            }

            return issues;
        }
    }
}
