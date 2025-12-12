using UnityEngine;

namespace Events_CTRLV
{
    public class EntityResetHandler : MonoBehaviour
    {
        private Vector3 initialPosition;
    
        private SpriteRenderer sr;
        private Collider2D col;

        void Awake()
        {
            initialPosition = transform.position;

            sr = GetComponent<SpriteRenderer>();
            col = GetComponent<Collider2D>();
        }

        public void HideEntity()
        {
            if (sr) sr.enabled = false;
            if (col) col.enabled = false;
        }

        public void ShowEntity()
        {
            if (sr) sr.enabled = true;
            if (col) col.enabled = true;
        }

        public void ResetEntity()
        {
            transform.position = initialPosition;
            
            // Reset forces (for enemies)
            if (TryGetComponent<Rigidbody2D>(out var rb))
            {
                rb.Sleep();
                rb.angularVelocity = 0f;
            }
            
            ShowEntity();
        }
    }
}