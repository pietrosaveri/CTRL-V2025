using System;
using UnityEngine;

namespace UnityLevelEditor.Data
{
    /// <summary>
    /// Configuration data for the player's spawn point.
    /// The level builder will reposition an existing player, not instantiate a new one.
    /// </summary>
    [Serializable]
    public class PlayerSpawnData
    {
        [Tooltip("Whether to set a custom spawn position (if false, player stays where it is)")]
        public bool hasCustomSpawn = true;

        [Tooltip("World position where the player should spawn")]
        public Vector3 spawnPosition;

        [Tooltip("Optional rotation for the player at spawn (euler angles)")]
        public Vector3 spawnRotation;

        [Tooltip("Whether the player should face right (true) or left (false) at spawn")]
        public bool facingRight = true;

        [Header("Advanced")]
        [Tooltip("Tag used to find the player in the scene")]
        public string playerTag = "Player";

        [Tooltip("If no tagged player found, use this name to search")]
        public string playerObjectName = "Player";

        /// <summary>
        /// Creates default player spawn data at a given position.
        /// </summary>
        public static PlayerSpawnData Create(Vector3 position, bool facingRight = true)
        {
            return new PlayerSpawnData
            {
                hasCustomSpawn = true,
                spawnPosition = position,
                spawnRotation = Vector3.zero,
                facingRight = facingRight,
                playerTag = "Player",
                playerObjectName = "Player"
            };
        }

        /// <summary>
        /// Creates player spawn data that keeps the player at its current position.
        /// </summary>
        public static PlayerSpawnData KeepCurrent()
        {
            return new PlayerSpawnData
            {
                hasCustomSpawn = false,
                playerTag = "Player",
                playerObjectName = "Player"
            };
        }
    }
}
