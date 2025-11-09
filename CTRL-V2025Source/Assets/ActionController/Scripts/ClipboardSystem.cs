using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace ActionController.Scripts
{
    public class ClipboardSystem : MonoBehaviour
    {
        public static ClipboardSystem Instance { get; private set; }

        public GameObject copiedObject;
        public Vector3 pastePosition;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void UpdatePastePosition(Vector3 startingPosition)
        {
            if (copiedObject != null)
            {

                Collider2D sourceCollider = copiedObject.GetComponent<Collider2D>();
                if (sourceCollider == null)
                {
                    Debug.LogWarning("Copied object has no collider — can't check overlap!");
                    return;
                }

                Vector2 size = sourceCollider.bounds.size * 0.98f;
                // Start by assuming we'll paste at the desired position (temp)
                Vector3 finalPos = startingPosition;

                // Raycast DOWN from above the paste position to find a surface
                float raycastStartHeight = 3f; // how far above we start looking
                RaycastHit2D groundHit = Physics2D.Raycast(
                    pastePosition + Vector3.up * raycastStartHeight,
                    Vector2.down,
                    raycastStartHeight + 5f,
                    ~0 // all layers
                );

                if (groundHit.collider != null)
                {
                    // Place the object so it rests on top of the surface
                    float objectHeight = size.y;
                    finalPos.y = groundHit.point.y + objectHeight / 2f + 0.01f;
                }

                // Final overlap check at this adjusted position
                Collider2D[] overlaps = Physics2D.OverlapBoxAll(finalPos, size, 0f);
                foreach (var overlap in overlaps)
                {
                    if (overlap.isTrigger) continue;
                    if (groundHit.collider != null && overlap == groundHit.collider) continue;
                    Debug.Log($"Can't paste — overlaps with {overlap.name}");
                    return;
                }

                pastePosition = finalPos;
            }
        }

        public void Copy(GameObject target)
        {
            copiedObject = target;
            Debug.Log($"Copied: {target.name}");
        }

        public void Paste()
        {
            if (copiedObject == null)
            {
                Debug.LogWarning("Nothing copied to paste!");
                return;
            }

            
            /*
            Collider2D sourceCollider = copiedObject.GetComponent<Collider2D>();
            if (sourceCollider == null)
            {
                Debug.LogWarning("Copied object has no collider — can't check overlap!");
                return;
            }

            Vector2 size = sourceCollider.bounds.size * 0.98f;
            
            // Start by assuming we'll paste at the desired position (temp)
            Vector3 finalPos = pastePosition;

            // Raycast DOWN from above the paste position to find a surface
            float raycastStartHeight = 3f; // how far above we start looking
            RaycastHit2D groundHit = Physics2D.Raycast(
                pastePosition + Vector3.up * raycastStartHeight,
                Vector2.down,
                raycastStartHeight + 5f,
                ~0 // all layers
            );

            if (groundHit.collider != null)
            {
                // Place the object so it rests on top of the surface
                float objectHeight = size.y;
                finalPos.y = groundHit.point.y + objectHeight / 2f + 0.01f;
            }

            // Final overlap check at this adjusted position
            Collider2D[] overlaps = Physics2D.OverlapBoxAll(finalPos, size, 0f);
            foreach (var overlap in overlaps)
            {
                if (overlap.isTrigger) continue;
                if (groundHit.collider != null && overlap == groundHit.collider) continue;
                Debug.Log($"Can't paste — overlaps with {overlap.name}");
                return;
            }
            
            */

            // Instantiate
            GameObject clone = Instantiate(copiedObject, pastePosition, Quaternion.identity);
            clone.name = copiedObject.name + "_Copy";
            Debug.Log($"Pasted {clone.name} at {pastePosition}");
        }


        private void OnDrawGizmosSelected()
        {
            if (copiedObject != null)
            {
                Gizmos.color = new Color(0f, 1f, 1f, 0.25f);
                Collider2D col = copiedObject.GetComponent<Collider2D>();
                if (col != null)
                    Gizmos.DrawCube(copiedObject.transform.position, col.bounds.size);
            }
        }
    }
}
