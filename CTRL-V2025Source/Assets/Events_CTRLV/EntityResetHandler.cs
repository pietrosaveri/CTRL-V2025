using UnityEngine;

namespace Events_CTRLV
{
    public class EntityResetHandler : MonoBehaviour
    {
        private Vector3 initialPosition;
        private SpriteRenderer sr;
        private Collider2D[] colliders;

        void Awake()
        {
            initialPosition = transform.position;
            sr = GetComponent<SpriteRenderer>();
            colliders = GetComponents<Collider2D>(); // Get every collider
        }

        public void HideEntity(GameObject go)
        {
            // Disable collisions with other enemies (same type)
            if (go != transform.parent.gameObject)
            {
                int playerLayer = LayerMask.NameToLayer("Player");
                int enemyLayer  = LayerMask.NameToLayer("Enemy");

                Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, true);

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
                int playerLayer = LayerMask.NameToLayer("Player");
                int enemyLayer  = LayerMask.NameToLayer("Enemy");

                Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, false);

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
                int playerLayer = LayerMask.NameToLayer("Player");
                int enemyLayer  = LayerMask.NameToLayer("Enemy");

                Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, false);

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
    }
}