using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityLevelEditor.Data
{
    /// <summary>
    /// Represents a single prefab instance to be placed in the level.
    /// Stores transform data and optional custom parameters for future extensibility.
    /// </summary>
    [Serializable]
    public class LevelObjectData
    {
        [Header("Prefab Reference")]
        [Tooltip("String ID that maps to a prefab in the PrefabDatabase")]
        public string prefabId;

        [Header("Transform")]
        [Tooltip("World position where the prefab will be instantiated")]
        public Vector3 position;
        
        [Tooltip("Rotation in euler angles")]
        public Vector3 rotation;
        
        [Tooltip("Scale of the object. Leave at (1,1,1) for default scale")]
        public Vector3 scale = Vector3.one;

        [Header("Instance Settings")]
        [Tooltip("Optional custom name for this instance in the hierarchy")]
        public string instanceName;
        
        [Tooltip("Whether this object should be active on spawn")]
        public bool activeOnSpawn = true;

        [Header("Custom Parameters")]
        [Tooltip("Key-value pairs for custom data (for triggers, events, etc.)")]
        public List<CustomParameter> customParameters = new List<CustomParameter>();

        /// <summary>
        /// Gets a custom parameter value by key.
        /// </summary>
        public string GetParameter(string key, string defaultValue = "")
        {
            var param = customParameters.Find(p => p.key == key);
            return param != null ? param.value : defaultValue;
        }

        /// <summary>
        /// Checks if a custom parameter exists.
        /// </summary>
        public bool HasParameter(string key)
        {
            return customParameters.Exists(p => p.key == key);
        }

        /// <summary>
        /// Creates a copy of this object data.
        /// </summary>
        public LevelObjectData Clone()
        {
            var clone = new LevelObjectData
            {
                prefabId = prefabId,
                position = position,
                rotation = rotation,
                scale = scale,
                instanceName = instanceName,
                activeOnSpawn = activeOnSpawn,
                customParameters = new List<CustomParameter>()
            };

            foreach (var param in customParameters)
            {
                clone.customParameters.Add(new CustomParameter { key = param.key, value = param.value });
            }

            return clone;
        }
    }

    /// <summary>
    /// A simple key-value pair for storing custom parameters.
    /// Used for future extensibility (triggers, events, special behaviors).
    /// </summary>
    [Serializable]
    public class CustomParameter
    {
        [Tooltip("Parameter name/key")]
        public string key;
        
        [Tooltip("Parameter value (stored as string, parse as needed)")]
        public string value;
    }
}
