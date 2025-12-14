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
            colliders = GetComponents<Collider2D>(); // 👈 TUTTI
        }

        public void HideEntity(GameObject go)
        {
            if (go != transform.parent.gameObject) return;

            if (sr) sr.enabled = false;
            foreach (var c in colliders)
                if (c) c.enabled = false;
        }

        public void ShowEntity(GameObject go)
        {
            if (go != transform.parent.gameObject) return;

            if (sr) sr.enabled = true;
            foreach (var c in colliders)
                if (c) c.enabled = true;
        }

        public void ResetEntity(GameObject go)
        {
            if (go != transform.parent.gameObject) return;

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