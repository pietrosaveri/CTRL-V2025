using System;
using UnityEngine;

namespace UnityLevelEditor.Data
{
    /// <summary>
    /// Configuration data for the camera in a level.
    /// Supports bounds configuration and basic camera settings.
    /// Works with Cinemachine confiner or custom camera controllers.
    /// </summary>
    [Serializable]
    public class CameraConfigData
    {
        [Header("Camera Bounds")]
        [Tooltip("Whether to configure camera bounds for this level")]
        public bool useBounds = true;

        [Tooltip("Minimum corner of the camera bounds (bottom-left)")]
        public Vector2 boundsMin;

        [Tooltip("Maximum corner of the camera bounds (top-right)")]
        public Vector2 boundsMax;

        [Header("Camera Settings")]
        [Tooltip("Whether to set orthographic size")]
        public bool setOrthographicSize = false;

        [Tooltip("Orthographic size for the camera")]
        public float orthographicSize = 10f;

        [Tooltip("Initial camera position (if not following player)")]
        public Vector3 initialPosition;

        [Header("Follow Settings")]
        [Tooltip("Whether the camera should follow the player")]
        public bool followPlayer = true;

        [Tooltip("Tag used to find the main camera")]
        public string cameraTag = "MainCamera";

        [Header("Confiner Settings (Cinemachine)")]
        [Tooltip("Name of the confiner collider object to update")]
        public string confinerObjectName = "Camera Confiner";

        [Tooltip("Offset for the confiner bounds center")]
        public Vector2 confinerOffset = Vector2.zero;

        /// <summary>
        /// Gets the bounds as a Rect.
        /// </summary>
        public Rect GetBoundsRect()
        {
            return new Rect(boundsMin.x, boundsMin.y, 
                boundsMax.x - boundsMin.x, 
                boundsMax.y - boundsMin.y);
        }

        /// <summary>
        /// Gets the center of the bounds.
        /// </summary>
        public Vector2 GetBoundsCenter()
        {
            return (boundsMin + boundsMax) / 2f;
        }

        /// <summary>
        /// Gets the size of the bounds.
        /// </summary>
        public Vector2 GetBoundsSize()
        {
            return boundsMax - boundsMin;
        }

        /// <summary>
        /// Creates camera config with specified bounds.
        /// </summary>
        public static CameraConfigData Create(float minX, float minY, float maxX, float maxY)
        {
            return new CameraConfigData
            {
                useBounds = true,
                boundsMin = new Vector2(minX, minY),
                boundsMax = new Vector2(maxX, maxY),
                followPlayer = true,
                cameraTag = "MainCamera"
            };
        }

        /// <summary>
        /// Creates camera config that calculates bounds from level objects.
        /// Call CalculateBoundsFromObjects after level is built.
        /// </summary>
        public static CameraConfigData CreateAutoBounds()
        {
            return new CameraConfigData
            {
                useBounds = false,
                followPlayer = true,
                cameraTag = "MainCamera"
            };
        }
    }
}
