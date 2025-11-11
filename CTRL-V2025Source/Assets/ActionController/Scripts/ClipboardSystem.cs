using System.Collections.Generic;
using System.Linq;
using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace ActionController.Scripts
{
    public class ClipboardSystem : MonoBehaviour
    {
        public static ClipboardSystem Instance { get; private set; }

        // Prototype we instantiate from on paste. Can be the original object (copy) or a hidden clone (cut)
        private GameObject _copiedObject;
        // Cached collider size at copy time for stable placement even if prototype is inactive
        private Vector2 _copiedSize;
        // Track whether the prototype was created by us so we can clean it up when overwritten
        private bool _ownsPrototype;
        // Track all the actions that we are interested in undoing
        private Stack<GameObject> _undoSequence = new Stack<GameObject>();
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
            if (target == null)
            {
                Debug.LogWarning("Copy target is null");
                return;
            }

            // Clean previous owned prototype, if any
            CleanupOwnedPrototype();

            var col = target.GetComponent<Collider2D>();
            if (col == null)
            {
                Debug.LogWarning("Target has no Collider2D — cannot copy for paste placement");
                return;
            }

            _copiedObject = target;
            _copiedSize = col.bounds.size * 0.98f;
            _ownsPrototype = false;
            Debug.Log($"Copied: {target.name}");
        }

        /// <summary>
        /// Cuts the target: copies it to clipboard and removes it from the scene.
        /// We capture a hidden prototype so pasting still works after the original is destroyed.
        /// </summary>
        public void Cut(GameObject target)
        {
            if (target == null)
            {
                Debug.LogWarning("Cut target is null");
                return;
            }

            var col = target.GetComponent<Collider2D>();
            if (col == null)
            {
                Debug.LogWarning("Target has no Collider2D — cannot cut for paste placement");
                return;
            }

            // Clean previous owned prototype, if any
            CleanupOwnedPrototype();

            // Store size before we destroy the original
            _copiedSize = col.bounds.size * 0.98f;

            // Create a hidden prototype we can instantiate from later
            GameObject proto = Instantiate(target);
            proto.name = target.name + "_Proto";
            // Keep it inactive so it doesn't affect gameplay; we will still be able to Instantiate from it
            proto.SetActive(false);

            // Ensure aura is not visible/stored as active on the prototype
            var protoAura = proto.GetComponent<AuraEffect>();
            if (protoAura != null) protoAura.SetVisible(false);
            // Also defensively disable any child named "Aura" copied from the source
            foreach (var r in proto.GetComponentsInChildren<Transform>(true))
            {
                if (r.name == "Aura") r.gameObject.SetActive(false);
            }

            _copiedObject = proto;
            _ownsPrototype = true;

            // Add a copy of the object to the Undo Stack,
            GameObject cutObject = Instantiate(target);
            cutObject.name = target.name + "_Undone";
            cutObject.SetActive(false);
            cutObject.tag = "Cut";
            _undoSequence.Push(cutObject);

            
            // Remove the original from the scene
            Destroy(target);
            Debug.Log($"Cut and copied: {proto.name}");
        }

        public void Paste(Vector3 position)
            _copiedObject = target;
            Debug.Log($"Copied: {target.name}");
        }

        public void Paste()
        {
            if (_copiedObject == null)
            {
                Debug.LogWarning("Nothing copied to paste!");
                return;
            }

            // Use cached size if available, else fall back to reading from prototype
            Vector2 size = _copiedSize;
            if (size == Vector2.zero)
            
            /*
            Collider2D sourceCollider = _copiedObject.GetComponent<Collider2D>();
            if (sourceCollider == null)
            {
                var sourceCollider = _copiedObject.GetComponent<Collider2D>();
                if (sourceCollider == null)
                {
                    Debug.LogWarning("Copied object has no collider — can't check overlap!");
                    return;
                }
                size = sourceCollider.bounds.size * 0.98f;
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
            GameObject clone = Instantiate(_copiedObject, finalPos, Quaternion.identity);
            
            // Add a copy of the object to the Undo Stack,, specifying that now it can be undone since it will be a copy
            clone.GetComponent<ClipboardCapabilities>().canUndo = true;
            clone.tag = "Pasted";
            _undoSequence.Push(clone);
            //AddToUndoStack(clone, "Pasted");
            
            // Ensure the pasted instance is active, even if the prototype we cut from is inactive
            if (!clone.activeSelf) clone.SetActive(true);
            clone.name = _copiedObject.name.Replace("_Proto", string.Empty) + "_Copy";

            // Ensure aura is not visible on pasted instance
            var aura = clone.GetComponent<AuraEffect>();
            if (aura != null) aura.SetVisible(false);
            foreach (var r in clone.GetComponentsInChildren<Transform>(true))
            {
                if (r.name == "Aura") r.gameObject.SetActive(false);
            }
            Debug.Log($"Pasted {clone.name} at {finalPos}");
            GameObject clone = Instantiate(_copiedObject, pastePosition, Quaternion.identity);
            clone.name = _copiedObject.name + "_Copy";
            Debug.Log($"Pasted {clone.name} at {pastePosition}");
        }


        public void Undo()
        {
            if (!_undoSequence.Any())
            {
                Debug.LogWarning("No undo sequence to undo!");
                return;
            }
            
            //Pops fromm the stack the oldest object
            GameObject undoneGO = _undoSequence.Pop();
            Debug.LogWarning($"Undoing {undoneGO.name}: {undoneGO.tag}");
            
            //If the object was pasted it destroys it
            if (undoneGO.CompareTag("Pasted")) Destroy(undoneGO);
            //If the object was cut it checks if it was the original
            else if (undoneGO.CompareTag("Cut"))
            {
                undoneGO.SetActive(true);
                if (undoneGO.GetComponent<ClipboardCapabilities>().canUndo)
                {
                    undoneGO.tag = "Pasted";
                    _undoSequence.Push(undoneGO);
                }
                // TODO
            } //else if (undoneGO.CompareTag("Fallen")) undoneGO.SetActive(true);
            

        }
        


        private void OnDrawGizmosSelected()
        {
            if (_copiedObject != null)
            {
                Gizmos.color = new Color(0f, 1f, 1f, 0.25f);
                Collider2D col = _copiedObject.GetComponent<Collider2D>();
                if (col != null)
                    Gizmos.DrawCube(_copiedObject.transform.position, col.bounds.size);
            }
        }

        private void CleanupOwnedPrototype()
        {
            if (_ownsPrototype && _copiedObject != null)
            {
                Destroy(_copiedObject);
            }
            _ownsPrototype = false;
            _copiedObject = null;
            _copiedSize = Vector2.zero;
        }
    }
}
