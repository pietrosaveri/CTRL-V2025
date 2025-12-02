using System;
using TarodevController;
using UnityEngine;

namespace ActionController.Scripts
{
    public class FanBlowing : MonoBehaviour
    {
        [Header("Force Settings")]
        [SerializeField] private float fanStrength = 200f;      // Max strength when very close
        [SerializeField] private float distanceMax = 3f;        // Distance at which force becomes 0

        [Header("Jitter Settings")]
        [SerializeField] private float jitterStrength = 50f;
        [SerializeField] private float jitterSpeed = 1f;

        [Header("Player Stats")]
        [SerializeField] private ScriptableStats playerControllerStats;

        private float playerFallAcceleration;
        private float noiseOffset;

        private void Awake()
        {
            noiseOffset = UnityEngine.Random.value * 100f;
            playerFallAcceleration = playerControllerStats.FallAcceleration;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            if (other.TryGetComponent<Rigidbody2D>(out var playerRb))
            {
                // Disable gravity while in fan
                playerControllerStats.FallAcceleration = 0f;

                Vector2 pushDirection = transform.up;

                // ------------------------------------------------------
                // 1️⃣ Compute distance along the fan's blowing direction
                // ------------------------------------------------------
                float projectedDistance = Vector2.Dot(
                    transform.position - other.transform.position,
                    pushDirection
                );
                projectedDistance = Mathf.Abs(projectedDistance);

                // ------------------------------------------------------
                // 2️⃣ Convert that distance into a scaling factor (0 → 1)
                // ------------------------------------------------------
                float distanceFactor = 1f - Mathf.Clamp01(projectedDistance / distanceMax);

                // ------------------------------------------------------
                // 3️⃣ Add smooth jitter (Perlin Noise)
                // ------------------------------------------------------
                float noise = (Mathf.PerlinNoise(Time.time * jitterSpeed, noiseOffset) - 0.5f) * 2f;

                // Total strength is the distance-faded strength + jitter
                float finalStrength = (fanStrength * distanceFactor) + (noise * jitterStrength);

                // ------------------------------------------------------
                // 4️⃣ Apply final force
                // ------------------------------------------------------
                playerRb.AddForce(pushDirection * finalStrength);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                // Re-enable the player’s normal falling acceleration
                playerControllerStats.FallAcceleration = playerFallAcceleration;
            }
        }
    }
}

