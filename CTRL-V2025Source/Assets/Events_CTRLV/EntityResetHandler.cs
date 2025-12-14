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

        public void HideEntity(GameObject go)
        {
            if (go != this.gameObject) return;
            if (sr) sr.enabled = false;
            if (col) col.enabled = false;
        }

        public void ShowEntity(GameObject go)
        {
            if (go != this.gameObject) return;
            if (sr) sr.enabled = true;
            if (col) col.enabled = true;
        }

        public void ResetEntity(GameObject go)
        {
            if (go != this.gameObject) return;

            transform.position = initialPosition;

            if (TryGetComponent<Rigidbody2D>(out var rb))
            {
                rb.Sleep();
                rb.angularVelocity = 0f;
            }

            ShowEntity(go);
        }
    }
}