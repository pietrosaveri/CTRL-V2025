using System;
using UnityEngine;

namespace UnityLevelEditor.Data
{
    /// <summary>
    /// Represents a single tile placement in a tilemap layer.
    /// Contains the tile reference (by string ID) and its grid position.
    /// </summary>
    [Serializable]
    public class TilePlacementData
    {
        [Tooltip("String ID that maps to a TileBase in the TileDatabase")]
        public string tileId;

        [Tooltip("Grid position where the tile will be placed")]
        public Vector3Int position;

        [Tooltip("Optional transform matrix for the tile (rotation, flip, etc.)")]
        public Matrix4x4 transform = Matrix4x4.identity;

        [Tooltip("Optional color tint for this tile instance")]
        public Color color = Color.white;

        /// <summary>
        /// Creates a simple tile placement with just ID and position.
        /// </summary>
        public static TilePlacementData Create(string tileId, int x, int y, int z = 0)
        {
            return new TilePlacementData
            {
                tileId = tileId,
                position = new Vector3Int(x, y, z),
                transform = Matrix4x4.identity,
                color = Color.white
            };
        }

        /// <summary>
        /// Creates a tile placement with horizontal flip.
        /// </summary>
        public static TilePlacementData CreateFlippedX(string tileId, int x, int y, int z = 0)
        {
            return new TilePlacementData
            {
                tileId = tileId,
                position = new Vector3Int(x, y, z),
                transform = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(-1, 1, 1)),
                color = Color.white
            };
        }

        /// <summary>
        /// Creates a tile placement with vertical flip.
        /// </summary>
        public static TilePlacementData CreateFlippedY(string tileId, int x, int y, int z = 0)
        {
            return new TilePlacementData
            {
                tileId = tileId,
                position = new Vector3Int(x, y, z),
                transform = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(1, -1, 1)),
                color = Color.white
            };
        }

        /// <summary>
        /// Creates a tile placement with a rotation (in 90-degree increments).
        /// </summary>
        public static TilePlacementData CreateRotated(string tileId, int x, int y, int rotationDegrees, int z = 0)
        {
            return new TilePlacementData
            {
                tileId = tileId,
                position = new Vector3Int(x, y, z),
                transform = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0, 0, rotationDegrees), Vector3.one),
                color = Color.white
            };
        }
    }
}
