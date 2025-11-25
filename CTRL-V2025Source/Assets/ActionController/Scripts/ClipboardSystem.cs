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
        public Vector3 originalPosition;
        public Quaternion originalRotation;
        public Vector3 originalScale;
        public string actionType; // "Pasted" or "Cut"

        public UndoData(GameObject gameObject, string type)
        {
            obj = gameObject;
            actionType = type;
            if (gameObject != null)
            {
                originalPosition = gameObject.transform.position;
                originalRotation = gameObject.transform.rotation;
                originalScale = gameObject.transform.localScale;
            }
        }
    }
    
    //*********************************************************************************************************************
    // ClipboardSystem
    //*********************************************************************************************************************
    public class ClipboardSystem : MonoBehaviour
    {
        public static ClipboardSystem Instance { get; private set; }
        
        [SerializeField] private RamSystem ramSystem;

        private GameObject _copiedObject;
        public GameObject CopiedObject => _copiedObject;
        private Vector2 _copiedSize;
        private bool _ownsPrototype;
        private Stack<UndoData> _undoSequence = new Stack<UndoData>();
        
        //Todo
        private Vector3? _pastePosition;
        public Vector3? PastePosition => _pastePosition;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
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

            // Check if this is a Capacitor - needs special handling to create independent copies
            var capacitor = target.GetComponent<Capacitor.Capacitor>();
            if (capacitor != null)
            {
                // Create a prototype snapshot for Capacitor (like Cut does)
                // This ensures each paste gets an independent countdown
                GameObject proto = Instantiate(target);
                proto.name = target.name + "_CopyProto";
                proto.SetActive(false);
                AuraCleanupUtility.HideAuraInHierarchy(proto);
                
                // Reset the prototype to fresh state
                var protoCapacitor = proto.GetComponent<Capacitor.Capacitor>();
                if (protoCapacitor != null)
                {
                    protoCapacitor.ResetToFreshState();
                }
                
                _copiedObject = proto;
                _ownsPrototype = true;
            }
            else
            {
                // For non-Capacitor objects, use direct reference as before
                _copiedObject = target;
                _ownsPrototype = false;
            }
            
            _copiedSize = box.bounds.size * 0.99f; // 1% di margine per evitare falsi positivi
            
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
            Debug.Log("Size "+ _copiedSize);

            // Prototype to keep in clipboard
            GameObject proto = Instantiate(target);
            proto.name = target.name + "_Proto";
            proto.SetActive(false);
            AuraCleanupUtility.HideAuraInHierarchy(proto);

            _copiedObject = proto;
            _ownsPrototype = true;
            
            // Notify Capacitor in prototype if it's being cut
            var capacitor = proto.GetComponent<Capacitor.Capacitor>();
            if (capacitor != null)
            {
                capacitor.OnCopiedToClipboard();
            }

            // Add to undo stack
            GameObject cutObject = Instantiate(target);
            cutObject.name = target.name + "_Undone";
            cutObject.SetActive(false);
            _undoSequence.Push(new UndoData(cutObject, "Cut"));

            Destroy(target);
            Debug.Log($"Cut and copied: {proto.name}");
            
            // Add Cut cost to RAM
            ramSystem.IncrementRam(RamSystem.Ability.Cut);
        }
        
        public void UpdatePastePosition(Vector3 origin, Vector2 lookDirection, DetectSettings settings)
        {
            if (_copiedObject != null)
            {
                /*// Use cached size instead of accessing potentially inactive collider
                if (_copiedSize == Vector2.zero)
                {
                    Debug.LogWarning("Copied object has no cached size — can't check overlap!");
                    return;
                }*/
                
                Vector3? validPos = FindValidPastePosition(origin, lookDirection, settings);
                _pastePosition = validPos;
                
                if (_pastePosition == null)
                {
                    //Debug.Log("Can't find valid paste position — all nearby positions are blocked!");
                }
            }
        }
        
        // Find valid paste position, directly near the player
        private Vector3? FindValidPastePosition(Vector3 origin, Vector2 lookDirection, DetectSettings settings)
        {
            if (_copiedObject == null) return null;
            
            Vector2 size = _copiedSize;
            Vector2 half = size * 0.5f;

            lookDirection = lookDirection.normalized;
            Vector3 targetPos = origin;

            // Get the base of the player from the collider
            Collider2D playerCollider = GetComponent<Collider2D>();
            float playerFootY = playerCollider != null ? playerCollider.bounds.min.y + 0.01f : origin.y;
            
            if (Mathf.Abs(lookDirection.x) > Mathf.Abs(lookDirection.y))
            {
                // LATERAL → right or left
                bool right = lookDirection.x > 0;
                targetPos.x = origin.x + (right ? settings.pasteOffset + half.x : -settings.pasteOffset - half.x);

                // Base of the object on the base of the player
                targetPos.y = playerFootY + half.y;
            }
            else
            {
                // VERTICAL → up o down
                bool up = lookDirection.y > 0;
                targetPos.y = origin.y + (up ? settings.pasteOffset + half.y : -settings.pasteOffset - half.y);
                targetPos.x = origin.x;
            }

            // Check collision with other objects
            Collider2D[] overlaps = Physics2D.OverlapBoxAll(targetPos, size, 0f);
            foreach (var c in overlaps)
            {
                if (!c.isTrigger)
                {
                    // Overlap
                    return null;
                }
            }
            //Debug.Log("size: " + size + " half: " + half + " origin.y: " + origin.y + " targetPos.y: " + targetPos.y);

            return targetPos;
        }



        
        // Paste
        public void Paste(Vector3 origin, Vector2 lookDirection, DetectSettings settings)
        {
            // Find valid position, null -> return
            Vector3? pastePos = FindValidPastePosition(origin, lookDirection, settings);
            if (!pastePos.HasValue) return;
            
            // Check if the Player has enough RAM to do it
            if (!ramSystem.CanPerform(RamSystem.Ability.Paste))
            {
                print("Not enough RAM available to Paste!");
                return;
            }

            GameObject clone = Instantiate(_copiedObject, pastePos.Value, Quaternion.identity);
            var capabilities = clone.GetComponent<ClipboardCapabilities>();
            if (capabilities != null) capabilities.canUndo = true;

            clone.name = _copiedObject.name.Replace("_Proto", "").Replace("_CopyProto", "") + "_Copy";
            clone.SetActive(true);
            AuraCleanupUtility.RemoveAuraFromHierarchy(clone);
            
            // Notify Capacitor if it's being pasted
            var capacitor = clone.GetComponent<Capacitor.Capacitor>();
            if (capacitor != null)
            {
                // Only call OnPastedFromClipboard if this was a Cut (frozen state)
                // For Copy, the capacitor is already in fresh state, just needs to be active
                if (capacitor.IsActive() || capacitor.GetRemainingTime() < capacitor.GetCountdownTime())
                {
                    // This was a Cut - resume from frozen state
                    capacitor.OnPastedFromClipboard();
                }
                // else: This was a Copy - already fresh, will activate when player approaches
            }

            // Add to undo stack
            _undoSequence.Push(new UndoData(clone, "Pasted"));
            Debug.Log($"Pasted {clone.name} at {pastePos.Value}");
            
            // Add Paste cost to RAM
            ramSystem.IncrementRam(RamSystem.Ability.Paste);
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
            if (undoData == null || undoData.obj == null) return;

            // Last action = Paste
            if (undoData.actionType == "Pasted")
            {
                Destroy(undoData.obj);
            }
            // Last action = Cut
            else if (undoData.actionType == "Cut")
            {
                undoData.obj.transform.position = undoData.originalPosition;
                undoData.obj.transform.rotation = undoData.originalRotation;
                undoData.obj.transform.localScale = undoData.originalScale;
                undoData.obj.SetActive(true);
                AuraCleanupUtility.RemoveAuraFromHierarchy(undoData.obj);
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
    }
}
