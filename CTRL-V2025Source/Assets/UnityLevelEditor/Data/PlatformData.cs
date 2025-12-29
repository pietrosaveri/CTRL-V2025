using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityLevelEditor.Data
{
    /// <summary>
    /// Defines a platform or ground section to be auto-generated with tiles.
    /// This allows procedural placement of tiles without manual painting.
    /// </summary>
    [Serializable]
    public class PlatformData
    {
        [Header("Platform Definition")]
        [Tooltip("Starting position of the platform (bottom-left corner)")]
        public Vector2Int startPosition;
        
        [Tooltip("Width of the platform in tiles")]
        public int width;
        
        [Tooltip("Height/thickness of the platform in tiles")]
        public int height = 1;
        
        [Header("Tile Configuration")]
        [Tooltip("Tile ID to use for this platform (from TileDatabase)")]
        public string tileId;
        
        [Tooltip("Optional different tile for the top surface")]
        public string topTileId;
        
        [Tooltip("Optional different tile for sides")]
        public string sideTileId;
        
        [Header("Style")]
        [Tooltip("If true, uses top/side tiles for varied appearance")]
        public bool useVariedTiles = false;
        
        [Tooltip("Layer/category for organization")]
        public string category = "Ground";

        /// <summary>
        /// Creates a simple horizontal platform.
        /// </summary>
        public static PlatformData CreateHorizontal(int startX, int startY, int width, string tileId, int height = 1)
        {
            return new PlatformData
            {
                startPosition = new Vector2Int(startX, startY),
                width = width,
                height = height,
                tileId = tileId,
                useVariedTiles = false,
                category = "Ground"
            };
        }

        /// <summary>
        /// Creates a platform with top/side tile variation.
        /// </summary>
        public static PlatformData CreateVaried(int startX, int startY, int width, int height, 
            string baseTileId, string topTileId, string sideTileId)
        {
            return new PlatformData
            {
                startPosition = new Vector2Int(startX, startY),
                width = width,
                height = height,
                tileId = baseTileId,
                topTileId = topTileId,
                sideTileId = sideTileId,
                useVariedTiles = true,
                category = "Ground"
            };
        }

        /// <summary>
        /// Generates all tile placements for this platform.
        /// </summary>
        public List<TilePlacementData> GenerateTilePlacements()
        {
            var tiles = new List<TilePlacementData>();

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    var tilePos = new Vector3Int(startPosition.x + x, startPosition.y + y, 0);
                    string selectedTileId = tileId;

                    // Use varied tiles if enabled
                    if (useVariedTiles)
                    {
                        // Top row
                        if (y == height - 1 && !string.IsNullOrEmpty(topTileId))
                        {
                            selectedTileId = topTileId;
                        }
                        // Side columns
                        else if ((x == 0 || x == width - 1) && !string.IsNullOrEmpty(sideTileId))
                        {
                            selectedTileId = sideTileId;
                        }
                    }

                    tiles.Add(TilePlacementData.Create(selectedTileId, tilePos.x, tilePos.y, tilePos.z));
                }
            }

            return tiles;
        }

        /// <summary>
        /// Gets the bounds of this platform.
        /// </summary>
        public BoundsInt GetBounds()
        {
            return new BoundsInt(startPosition.x, startPosition.y, 0, width, height, 1);
        }

        /// <summary>
        /// Checks if a point is within this platform.
        /// </summary>
        public bool Contains(Vector2Int point)
        {
            return point.x >= startPosition.x && point.x < startPosition.x + width &&
                   point.y >= startPosition.y && point.y < startPosition.y + height;
        }
    }
}
