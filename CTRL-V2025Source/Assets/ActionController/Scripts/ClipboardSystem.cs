using System.Collections.Generic;
using System.Linq;
using System;
using System.Numerics;
using UnityEngine;
using UnityEngine.Serialization;
using UI.Scripts;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

namespace ActionController.Scripts
{
    /// <summary>
    /// Data structure to store undo information including original transform data.
    /// </summary>
    [System.Serializable]
    public class UndoData
    {
        public GameObject obj;
        public Vector3 originalPosition;
        public Quaternion originalRotation;
        public Vector3 originalScale;
        public string actionType; // "Pasted" or "Cut"

        public UndoData(GameObject gameObject, string type)
        {
            obj = gameObject;
            actionType = type;
            
            // Store original transform data
            if (gameObject != null)
            {
                originalPosition = gameObject.transform.position;
                originalRotation = gameObject.transform.rotation;
                originalScale = gameObject.transform.localScale;
            }
        }
    }

    public class ClipboardSystem : MonoBehaviour
    {
        public static ClipboardSystem Instance { get; private set; }

        // Prototype we instantiate from on paste. Can be the original object (copy) or a hidden clone (cut)
        public GameObject copiedObject;
        // Cached collider size at copy time for stable placement even if prototype is inactive
        private Vector2 _copiedSize;
        // Track whether the prototype was created by us so we can clean it up when overwritten
        private bool _ownsPrototype;
        // Track all the actions that we are interested in undoing
        private Stack<UndoData> _undoSequence = new Stack<UndoData>();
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
                // Use cached size instead of accessing potentially inactive collider
                if (_copiedSize == Vector2.zero)
                {
                    Debug.LogWarning("Copied object has no cached size — can't check overlap!");
                    return;
                }

                Vector2 size = _copiedSize;
                
                // Try to find a valid position using a search pattern
                Vector3 validPosition = FindValidPastePosition(startingPosition, size);
                
                if (validPosition != Vector3.zero)
                {
                    pastePosition = validPosition;
                }
                else
                {
                    pastePosition = Vector3.zero;
                    Debug.Log("Can't find valid paste position — all nearby positions are blocked!");
                }
            }
        }

        /// <summary>
        /// Finds a valid non-overlapping position for pasting, searching in a spiral pattern
        /// if the initial position is blocked.
        /// </summary>
        private Vector3 FindValidPastePosition(Vector3 startingPosition, Vector2 size)
        {
            // Try positions in a spiral search pattern
            Vector3[] offsets = new Vector3[]
            {
                Vector3.zero,                           // Original position
                Vector3.right * size.x,                 // Right
                Vector3.left * size.x,                  // Left
                Vector3.up * size.y,                    // Up
                Vector3.down * size.y,                  // Down (usually not useful but included)
                new Vector3(size.x, size.y, 0),        // Top-right
                new Vector3(-size.x, size.y, 0),       // Top-left
                new Vector3(size.x, -size.y, 0),       // Bottom-right
                new Vector3(-size.x, -size.y, 0),      // Bottom-left
                Vector3.right * size.x * 2,            // Further right
                Vector3.left * size.x * 2,             // Further left
            };

            foreach (Vector3 offset in offsets)
            {
                Vector3 candidatePos = startingPosition + offset;
                
                // Raycast DOWN from above the candidate position to find a surface
                float raycastStartHeight = 3f;
                RaycastHit2D groundHit = Physics2D.Raycast(
                    candidatePos + Vector3.up * raycastStartHeight,
                    Vector2.down,
                    raycastStartHeight + 5f,
                    ~0 // all layers
                );

                if (groundHit.collider != null)
                {
                    // Place the object so it rests on top of the surface
                    float objectHeight = size.y;
                    // if we want we can Add a small extra margin but for now no
                    candidatePos.y = groundHit.point.y + objectHeight / 2f;
                }
                else
                {
                    // No ground found at this position, skip it
                    continue;
                }

                // Check if this position is free from overlaps
                if (IsPositionFree(candidatePos, size, groundHit.collider))
                {
                    return candidatePos;
                }
            }

            return Vector3.zero; // No valid position found
        }

        /// <summary>
        /// Checks if a position is free from overlapping colliders.
        /// </summary>
        private bool IsPositionFree(Vector3 position, Vector2 size, Collider2D groundCollider)
        {
            // Use full size to ensure no overlaps, with a small margin
            Vector2 checkSize = size * 1.02f; // Slightly larger to add spacing
            
            Collider2D[] overlaps = Physics2D.OverlapBoxAll(position, checkSize, 0f);
            
            foreach (var overlap in overlaps)
            {
                // Ignore triggers
                if (overlap.isTrigger) continue;
                
                // Special handling for ground collider:
                // We only ignore it if we're positioned ABOVE it (not inside it)
                if (groundCollider != null && overlap == groundCollider)
                {
                    // Calculate if we're actually resting on top of the ground
                    float ourBottom = position.y - size.y / 2f;
                    float groundTop = groundCollider.bounds.max.y;
                    
                    // If our bottom is at or above the ground's top, we're resting on it - OK to ignore
                    // Add a small tolerance for floating point errors
                    if (ourBottom >= groundTop - 0.1f)
                    {
                        continue;
                    }
                    // Otherwise we're overlapping with the ground - not valid
                }
                
                Debug.Log($"Position {position} blocked by {overlap.name}");
                // Found an overlapping solid object
                return false;
            }
            
            // No overlaps found, position is free
            return true;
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

            copiedObject = target;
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
            
            // Use centralized aura cleanup utility for the prototype
            AuraCleanupUtility.HideAuraInHierarchy(proto);

            copiedObject = proto;
            _ownsPrototype = true;

            // Store the original object for undo with its transform data
            GameObject cutObject = Instantiate(target);
            cutObject.name = target.name + "_Undone";
            cutObject.SetActive(false);
            
            // Create UndoData with original position before destroying
            UndoData undoData = new UndoData(cutObject, "Cut");
            _undoSequence.Push(undoData);

            
            // Remove the original from the scene
            Destroy(target);
            Debug.Log($"Cut and copied: {proto.name}");
        }

        public void Paste()
        {
            if (copiedObject == null)
            {
                Debug.LogWarning("Nothing copied to paste!");
                return;
            }

            if (pastePosition == Vector3.zero)
            {
                Debug.LogWarning("Too far to paste!!");
                return;
            }

            // Instantiate
            GameObject clone = Instantiate(copiedObject, pastePosition, Quaternion.identity);
            
            // Add null check for ClipboardCapabilities component
            var capabilities = clone.GetComponent<ClipboardCapabilities>();
            if (capabilities != null)
            {
                capabilities.canUndo = true;
            }
            
            // Ensure the pasted instance is active, even if the prototype we cut from is inactive
            if (!clone.activeSelf) clone.SetActive(true);
            clone.name = copiedObject.name.Replace("_Proto", string.Empty) + "_Copy";

            // Use centralized aura cleanup utility
            AuraCleanupUtility.RemoveAuraFromHierarchy(clone);
            
            // Add to undo stack
            UndoData undoData = new UndoData(clone, "Pasted");
            _undoSequence.Push(undoData);
            
            Debug.Log($"Pasted {clone.name} at {pastePosition}");
        }


        public void Undo()
        {
            if (!_undoSequence.Any())
            {
                Debug.LogWarning("No undo sequence to undo!");
                return;
            }
            
            // Pop the most recent action (LIFO)
            UndoData undoData = _undoSequence.Pop();
            
            if (undoData == null || undoData.obj == null)
            {
                Debug.LogWarning("Undo data is null or object has been destroyed!");
                return;
            }
            
            Debug.Log($"Undoing {undoData.obj.name}: {undoData.actionType}");
            
            if (undoData.actionType == "Pasted")
            {
                // If the object was pasted, destroy it
                Destroy(undoData.obj);
                Debug.Log($"Destroyed pasted object: {undoData.obj.name}");
            }
            else if (undoData.actionType == "Cut")
            {
                // If the object was cut, restore it at its original position
                undoData.obj.transform.position = undoData.originalPosition;
                undoData.obj.transform.rotation = undoData.originalRotation;
                undoData.obj.transform.localScale = undoData.originalScale;
                undoData.obj.SetActive(true);
                
                // Clean up any aura that might have been added
                AuraCleanupUtility.RemoveAuraFromHierarchy(undoData.obj);
                
                Debug.Log($"Restored cut object: {undoData.obj.name} at position {undoData.originalPosition}");
            }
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

        private void CleanupOwnedPrototype()
        {
            if (_ownsPrototype && copiedObject != null)
            {
                Destroy(copiedObject);
            }
            _ownsPrototype = false;
            copiedObject = null;
            _copiedSize = Vector2.zero;
        }
    }
}
