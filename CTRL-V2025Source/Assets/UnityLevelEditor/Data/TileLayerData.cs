using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityLevelEditor.Data
{
    /// <summary>
    /// Represents a single tilemap layer in the level.
    /// Each layer contains a list of tile placements and configuration for the tilemap.
    /// </summary>
    [Serializable]
    public class TileLayerData
    {
        [Header("Layer Identification")]
        [Tooltip("Unique ID for this tilemap layer (e.g., 'Ground', 'Hazards', 'Background')")]
        public string tilemapId;
        
        [Tooltip("Display name for the hierarchy")]
        public string displayName;

        [Header("Layer Settings")]
        [Tooltip("Sorting layer name for rendering order")]
        public string sortingLayerName = "Default";
        
        [Tooltip("Order within the sorting layer")]
        public int sortingOrder = 0;

        [Header("Tile Placements")]
        [Tooltip("All tiles to place in this layer")]
        public List<TilePlacementData> tiles = new List<TilePlacementData>();

        /// <summary>
        /// Gets the bounds of all tiles in this layer.
        /// </summary>
        public BoundsInt GetBounds()
        {
            if (tiles.Count == 0)
                return new BoundsInt();

            int minX = int.MaxValue, minY = int.MaxValue;
            int maxX = int.MinValue, maxY = int.MinValue;

            foreach (var tile in tiles)
            {
                minX = Mathf.Min(minX, tile.position.x);
                minY = Mathf.Min(minY, tile.position.y);
                maxX = Mathf.Max(maxX, tile.position.x);
                maxY = Mathf.Max(maxY, tile.position.y);
            }

            return new BoundsInt(minX, minY, 0, maxX - minX + 1, maxY - minY + 1, 1);
        }

        /// <summary>
        /// Checks if a tile exists at the given position.
        /// </summary>
        public bool HasTileAt(Vector3Int position)
        {
            return tiles.Exists(t => t.position == position);
        }

        /// <summary>
        /// Gets the tile data at a specific position, or null if none exists.
        /// </summary>
        public TilePlacementData GetTileAt(Vector3Int position)
        {
            return tiles.Find(t => t.position == position);
        }
    }
}
