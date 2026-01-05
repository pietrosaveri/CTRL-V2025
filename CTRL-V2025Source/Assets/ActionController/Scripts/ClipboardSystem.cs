using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ActionController.Settings;
using UI.Scripts;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

namespace ActionController.Scripts
{
    //********************************************************************************************************************
    // UndoData
    //********************************************************************************************************************
    [System.Serializable]
    public class UndoData
    {
        public GameObject obj;

        public enum ActionType
        {
            Cut,
            Paste,
            Restored
        } // "Pasted" or "Cut",
          // "Restored" is utilized for generic environment objects

        public ActionType actionType;

        //To undo the cut
        public UndoData(GameObject cutGo, ActionType type)
        {
            obj = cutGo;
            actionType = type;
        }
    }
    
    
    //*********************************************************************************************************************
    // PasteCheckResult
    //*********************************************************************************************************************
    public struct PasteCheckResult
    {
        public Vector3 Position;
        public bool Blocked;

        public PasteCheckResult(Vector3 pos, bool isBlocked)
        {
            Position = pos;
            Blocked = isBlocked;
        }
    }


    //*********************************************************************************************************************
    // ClipboardSystem
    //*********************************************************************************************************************
    public class ClipboardSystem : MonoBehaviour
    {
        private static ClipboardSystem Instance { get; set; }

        [SerializeField] private RamSystem ramSystem;
        public RamSystem RamSystem => ramSystem;

        [Header("Audio")]
        [SerializeField] private AudioClip pasteSound;
        private AudioSource _audioSource;

        private GameObject _copiedObject;         // Copied object
        public GameObject CopiedObject => _copiedObject;
        private Vector2 _copiedSize; // Copied object size
        private bool _ownsPrototype;
        private Stack<UndoData> _undoSequence = new Stack<UndoData>();
        public Stack<UndoData> UndoSequence => _undoSequence;
        [SerializeField] private float _timeBeforeBlockDelete = 5f;

        //Todo
        private PasteCheckResult? _pasteCheckResult;
        public PasteCheckResult? PasteCheckResult => _pasteCheckResult;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            
            // Initialize AudioSource
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
        }

        // Copy
        public void Copy(GameObject target)
        {
            if (target == null) return;
            
            // Check if the Player has enough RAM to do it
            if (!ramSystem.CanPerform(RamSystem.Ability.Copy))
            {
                print("Not enough RAM available to Copy!");
                return;
            }

            CleanupOwnedPrototype();

            // Get collider
            var box = target.GetComponent<BoxCollider2D>();
            if (box == null) return;

            _copiedSize = box.bounds.size * 0.99f; // 1% di to avoid false positives

            // Create a detached prototype for the clipboard (same logic as Cut)
            GameObject proto = Instantiate(target);
            proto.name = target.name + "_CopyProto";
            proto.SetActive(false);
            AuraCleanupUtility.HideAuraInHierarchy(proto);

            _copiedObject = proto;
            _ownsPrototype = true;
            
            Debug.Log($"Copied: {target.name}");

            // Add Copy cost to RAM
            ramSystem.IncrementRam(RamSystem.Ability.Copy);
            Debug.Log($"Copied: {target.name} with size {_copiedSize}");
        }

        // Cut
        public void Cut(GameObject target)
        {
            if (target == null) return;
            
            // Check if the Player has enough RAM to do it
            if (!ramSystem.CanPerform(RamSystem.Ability.Cut))
            {
                print("Not enough RAM available to Cut!");
                return;
            }

            var box = target.GetComponent<BoxCollider2D>();
            if (box == null) return;

            CleanupOwnedPrototype();
            _copiedSize = box.bounds.size * 0.99f;
            Debug.Log("Size " + _copiedSize);

            // Prototype to keep in clipboard
            GameObject proto = Instantiate(target);
            proto.name = target.name + "_Proto";
            proto.SetActive(false);
            AuraCleanupUtility.HideAuraInHierarchy(proto);

            _copiedObject = proto;
            _ownsPrototype = true;
            
            // Add to undo stack
            _undoSequence.Push(new UndoData(target, UndoData.ActionType.Cut));
            target.SetActive(false);
            Debug.Log($"Cut and copied: {proto.name}");

            // Add Cut cost to RAM
            ramSystem.IncrementRam(RamSystem.Ability.Cut);
        }

        public void UpdatePastePosition(Vector3 origin, Vector2 lookDirection, DetectSettings settings)
        {
            if (_copiedObject != null)
            {
                _pasteCheckResult = GetValidPastePosition(origin, lookDirection, settings);
            }
        }

        /// <summary>
        /// Get the position in which the copied object would be pasted based on the position of the player and the position he is looking
        /// </summary>
        /// <param name="origin">Transform of the player (center of the base)</param>
        /// <param name="lookDirection">Direction in which the player is looking</param>
        /// <param name="settings">Settings used for the offsets</param>
        /// <returns></returns>
        private PasteCheckResult? GetValidPastePosition(Vector3 origin, Vector2 lookDirection, DetectSettings settings)
        {
            if (_copiedObject == null) return null;

            Vector2 size = _copiedSize;
            Vector2 half = size * 0.5f;

            lookDirection = lookDirection.normalized;
            Vector3 targetPos = origin;
            
            bool blocked = false; // assume initially that paste is allowed


            // Get the base of the player from the collider
            Collider2D playerCollider = GetComponent<Collider2D>();
            float playerFootY = playerCollider != null ? playerCollider.bounds.min.y + 0.01f : origin.y;

            if (Mathf.Abs(lookDirection.x) > Mathf.Abs(lookDirection.y))
            {
                // LATERAL → right or left
                bool right = lookDirection.x > 0;
                targetPos.x = origin.x + (right ? settings.horizontalPasteOffset + half.x : -settings.horizontalPasteOffset - half.x);

                // Base of the object on the base of the player
                targetPos.y = playerFootY + half.y + 0.01f;
            }
            else
            {
                // VERTICAL → up o down
                bool up = lookDirection.y > 0;
                targetPos.y = origin.y + (up ? settings.upwardPasteOffset + half.y : -settings.downwardPasteOffset - half.y);
                targetPos.x = origin.x;
            }

            // Check collision with other objects
            Collider2D[] overlaps = Physics2D.OverlapBoxAll(targetPos, size, 0f);
            foreach (var c in overlaps)
            {
                // Old elegant generalized version (literally no reason to paste on top of something)
                // blocked = true; // cannot paste here
                // break;
                
                // Simo's version (to paste over some isTrigger colliders like wind for fans or projectiles and lasers for stopping them)
                if (
                    !c.isTrigger || 
                    c.GetComponent<NoPasteZone>() != null ||
                    c.gameObject.layer == LayerMask.NameToLayer("NoPasteOver")
                )
                {
                    blocked = true; // cannot paste here
                    break;
                }
            }
            //Debug.Log("size: " + size + " half: " + half + " origin.y: " + origin.y + " targetPos.y: " + targetPos.y);

            return new PasteCheckResult(targetPos, blocked);
        }




        // Paste
        public void Paste(Vector3 origin, Vector2 lookDirection, DetectSettings settings)
        {
            var pasteResult = _pasteCheckResult;
            if (!pasteResult.HasValue || pasteResult.Value.Blocked) return;
            
            
            // Check if the Player has enough RAM to do it
            if (!ramSystem.CanPerform(RamSystem.Ability.Paste))
            {
                print("Not enough RAM available to Paste!");
                return;
            }

            GameObject clone = Instantiate(_copiedObject, pasteResult.Value.Position, Quaternion.identity);
            var capabilities = clone.GetComponent<ClipboardCapabilities>();
            if (capabilities != null)
            {
                capabilities.canUndo = true;
                capabilities.canCopy = false;
                capabilities.canCut = false;
            }

            clone.name = _copiedObject.name.Replace("_Proto", "").Replace("_CopyProto", "") + "_Copy";
            clone.SetActive(true);
            AuraCleanupUtility.RemoveAuraFromHierarchy(clone);
     
            // Add to undo stack
            _undoSequence.Push(new UndoData(clone, UndoData.ActionType.Paste));
            Debug.Log($"Pasted {clone.name} at {pasteResult.Value.Position}");
            
            // Play paste sound effect
            if (pasteSound != null && _audioSource != null)
            {
                _audioSource.PlayOneShot(pasteSound);
            }

            // Add Paste cost to RAM
            ramSystem.IncrementRam(RamSystem.Ability.Paste);
            
            var timed = clone.GetComponent<TimedDestroyUndoable>();
            if (timed == null)
                timed = clone.AddComponent<TimedDestroyUndoable>();
            
            timed.StartTimer(_timeBeforeBlockDelete);
        }

        // Undo
        public void Undo()
        {
            // Check if the Player has enough RAM to do it
            if (!ramSystem.CanPerform(RamSystem.Ability.Undo))
            {
                print("Not enough RAM available to Undo!");
                return;
            }
            if (!_undoSequence.Any()) return;

            UndoData undoData = _undoSequence.Pop();
            while (undoData.obj == null)
            {
                if (!_undoSequence.Any()) return;
                undoData = _undoSequence.Pop();
            }

            // Last action = Paste
            if (undoData.actionType == UndoData.ActionType.Paste)
            {
                Destroy(undoData.obj);
            }
            // Last action = Cut
            else if (undoData.actionType == UndoData.ActionType.Cut)
            {
                undoData.obj.SetActive(true);
                AuraCleanupUtility.RemoveAuraFromHierarchy(undoData.obj);
            }
            else if (undoData.actionType == UndoData.ActionType.Restored)
            {
                undoData.obj.SetActive(!undoData.obj.activeInHierarchy);
                
                var timed = undoData.obj.GetComponent<TimedDestroyUndoable>();
                if (timed != null)
                    timed.ResetTimer();
            }
            
            // Add Undo cost to RAM
            ramSystem.IncrementRam(RamSystem.Ability.Undo);
        }

        private void CleanupOwnedPrototype()
        {
            if (_ownsPrototype && _copiedObject != null)
                Destroy(_copiedObject);

            _ownsPrototype = false;
            _copiedObject = null;
            //_copiedSize = Vector2.zero;
        }

        public bool CanPerform(RamSystem.Ability ability)
        {
            return ramSystem.CanPerform(ability);
        }

        public void AddToUndoStack(GameObject undoneGo)
        {
            var timed = undoneGo.GetComponent<TimedDestroyUndoable>();
            if (timed != null)
                timed.CancelDestroy(); 
            
            _undoSequence.Push(new UndoData(undoneGo, UndoData.ActionType.Restored));
        }

        /*IEnumerator DestroyPastedObject(GameObject go)
        {
            float duration = _timeBeforeBlockDelete;
            float elapsed = 0f;

            // Get renderers (works for objects with multiple sprites)
            var renderers = go.GetComponentsInChildren<SpriteRenderer>();

            // Store original colors
            Color[] originalColors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
                originalColors[i] = renderers[i].color;

            while (elapsed < duration)
            {
                float t = elapsed / duration;

                // Fade each renderer
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (!renderers[i]) continue;
                    Color c = originalColors[i];
                    c.a = Mathf.Lerp(1f, 0f, t);
                    renderers[i].color = c;
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            // Ensure fully transparent at the end
            for (int i = 0; i < renderers.Length; i++)
            {
                if (!renderers[i]) continue;
                Color c = originalColors[i];
                c.a = 0f;
                renderers[i].color = c;
            }

            Destroy(go);
        }*/

        public void Reset()
        {
            _copiedObject = null;
        }
    }
}
