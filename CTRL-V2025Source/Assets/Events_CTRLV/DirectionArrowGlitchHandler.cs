using UnityEngine;

namespace Events_CTRLV
{
    public class DirectionArrowGlitchHandler : MonoBehaviour
    {
        [Header("Arrow Sprite")]
        [SerializeField] private SpriteRenderer arrowRenderer; // Child arrow (sprite renderer)
        [SerializeField] private float baseRadius = 0.6f;      // Distance from player
        [SerializeField] private float scaleAmplitude = 0.2f;  // How much big/little
        [SerializeField] private float scaleSpeed = 2f;        // Pulse speed

        private Transform target;        // Runtime target passed from GameObjectEventChannel (Passed Enemy_DeadPixel)
        private Vector3 originalScale;
        
        [SerializeField] private float centerYOffset = 0.4f; // center of the player

        private void Awake()
        {
            if (arrowRenderer != null)
            {
                arrowRenderer.gameObject.SetActive(false);
                originalScale = arrowRenderer.transform.localScale;
            }
        }

        public void ActivateArrowFromEnemy(GameObject enemyGO)
        {
            if (enemyGO == null) return;

            // Search PurificationPoint from Enemy_DeadPixel
            Transform purification = enemyGO.transform.Find("PurificationPoint");
            if (purification == null)
            {
                Debug.LogWarning("PurificationPoint not found!");
                return;
            }

            target = purification;
            arrowRenderer.gameObject.SetActive(true);
        }

        public void DeactivateArrow()
        {
            target = null;
            arrowRenderer.gameObject.SetActive(false);
            arrowRenderer.transform.localScale = originalScale;
        }

        private void Update()
        {
            if (target == null || arrowRenderer == null) return;
            
            // From center of the player
            Vector3 playerCenter = transform.position + Vector3.up * centerYOffset;
            
            // Direction towards target
            Vector2 dir = (target.position - playerCenter).normalized;
            
            // Position around player
            Vector2 offset = dir * baseRadius;
            arrowRenderer.transform.position = playerCenter + (Vector3)offset;

            // Rotation towards target
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            arrowRenderer.transform.rotation = Quaternion.Euler(0, 0, angle);

            // Scale pulsation
            float scaleOffset = Mathf.Sin(Time.time * scaleSpeed) * scaleAmplitude;
            arrowRenderer.transform.localScale = originalScale * (1f + scaleOffset);
        }
    }
}
