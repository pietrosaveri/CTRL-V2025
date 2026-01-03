using System.Runtime.CompilerServices;
using UnityEngine;

namespace Camera
{
    public class FollowPlayerCamera : MonoBehaviour
    {
        /// <summary>
        /// Smoothly follows the player horizontally, and vertically only when the player
        /// moves beyond vertical thresholds. The top and bottom thresholds are independent.
        /// </summary>

        [Header("Target")]
        [SerializeField] private Transform target;

        [Header("Camera Follow Settings")]
        [Tooltip("How smoothly the camera follows movement (0 = instant, 1 = slow)")]
        [Range(0f, 1f)]
        [SerializeField] private float smoothSpeed = 0.125f;

        [Tooltip("Vertical offset for the base camera height")]
        [SerializeField] private float baseYOffset = 0f;

        [Tooltip("Upward distance before the camera starts following")]
        [SerializeField] private float topThreshold = 2f;

        [Tooltip("Downward distance before the camera starts following")]
        [SerializeField] private float bottomThreshold = 1f;

        [Tooltip("Offsets on the 3 axes, including Z depth")]
        [SerializeField] private Vector3 additionalOffset = new Vector3(0, 0, -10);

        private float _targetY; // camera's intended Y position

        // Public properties for CameraZone to modify settings
        public float TopThreshold
        {
            get => topThreshold;
            set => topThreshold = value;
        }

        public float BottomThreshold
        {
            get => bottomThreshold;
            set => bottomThreshold = value;
        }

        public float BaseYOffset
        {
            get => baseYOffset;
            set => baseYOffset = value;
        }

        private void Start()
        {
            _targetY = transform.position.y;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            // Always follow X
            float targetX = target.position.x;

            // Player's Y relative to camera
            float playerY = target.position.y + baseYOffset;
            float cameraY = _targetY;

            // Separate thresholds for upward and downward movement
            if (playerY > cameraY + topThreshold)
            {
                // Move camera up but leave a small headroom
                _targetY = playerY - topThreshold;
            }
            else if (playerY < cameraY - bottomThreshold)
            {
                // Move camera down but leave a small floor margin
                _targetY = playerY + bottomThreshold;
            }

            // Smooth vertical follow
            float smoothedY = Mathf.Lerp(transform.position.y, _targetY, smoothSpeed);

            // Combine final camera position
            Vector3 desiredPosition = new Vector3(targetX, smoothedY, 0) + additionalOffset;
            transform.position = desiredPosition;
        }
    }
}