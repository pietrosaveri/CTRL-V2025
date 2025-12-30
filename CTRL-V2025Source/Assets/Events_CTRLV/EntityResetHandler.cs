using UnityEngine;

namespace Events_CTRLV
{
    public class EntityResetHandler : MonoBehaviour
    {
        private Vector3 initialPosition;
        private SpriteRenderer sr;
        private Collider2D[] colliders;
        private Color originalColor;

        void Awake()
        {
            initialPosition = transform.position;
            sr = GetComponent<SpriteRenderer>();
            colliders = GetComponents<Collider2D>(); // Get every collider (trigger and not trigger)
            
            if (sr)
                originalColor = sr.color;
        }
        
        void OnEnable()
        {
            int player = LayerMask.NameToLayer("Player");
            int myLayer = transform.parent.gameObject.layer;

            Physics2D.IgnoreLayerCollision(player, myLayer, false);
        }


        public void HideEntity(GameObject go)
        {
            // Disable collisions with other enemies (same type)
            if (go != transform.parent.gameObject)
            {
                if (go.layer == LayerMask.NameToLayer("EnemyDeadPixel") ||
                    go.layer == LayerMask.NameToLayer("EnemyBug"))
                {
                    int playerLayer = LayerMask.NameToLayer("Player");
                    int targetLayer = go.layer;

                    Physics2D.IgnoreLayerCollision(playerLayer, targetLayer, true);

                    // Set semi-transparent
                    SetOpacity(0.5f);
                }

                return;
            }

            // Disable entity colliders and sprite
            if (sr) sr.enabled = false;
            foreach (var c in colliders)
                if (c) c.enabled = false;
        }

        public void ShowEntity(GameObject go)
        {
            // Enable collisions with other enemies (same type)
            if (go != transform.parent.gameObject)
            {
                if (go.layer == LayerMask.NameToLayer("EnemyDeadPixel") ||
                    go.layer == LayerMask.NameToLayer("EnemyBug"))
                {
                    int playerLayer = LayerMask.NameToLayer("Player");
                    int targetLayer = go.layer;

                    Physics2D.IgnoreLayerCollision(playerLayer, targetLayer, false);

                    // Set default opacity
                    SetOpacity(1f);
                }

                return;
            }

            // Enable entity colliders and sprite
            if (sr) sr.enabled = true;
            foreach (var c in colliders)
                if (c) c.enabled = true;
        }

        public void ResetEntity(GameObject go)
        {
            // Enable collisions with other enemies (same type)
            if (go != transform.parent.gameObject)
            {
                if (go.layer == LayerMask.NameToLayer("EnemyDeadPixel") ||
                    go.layer == LayerMask.NameToLayer("EnemyBug"))
                {
                    int playerLayer = LayerMask.NameToLayer("Player");
                    int targetLayer = go.layer;

                    Physics2D.IgnoreLayerCollision(playerLayer, targetLayer, false);

                    // Set default opacity
                    SetOpacity(1f);
                }

                return;
            }

            // Reset entity position
            transform.position = initialPosition;
            if (TryGetComponent<Rigidbody2D>(out var rb))
            {
                rb.Sleep(); // No knockback to enemies
                rb.angularVelocity = 0f;
            }

            // call method above
            ShowEntity(go);
        }
        
        private void SetOpacity(float alpha)
        {
            if (!sr) return;

            Color c = sr.color;
            c.a = alpha;
            sr.color = c;
        }

    }
}