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
        private Vector3 _pastePosition;
        public Vector3 PastePosition => _pastePosition;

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

            CleanupOwnedPrototype();

            var col = target.GetComponent<Collider2D>();
            if (col == null) return;

            _copiedObject = target;
            _copiedSize = col.bounds.size * 0.98f;
            _ownsPrototype = false;
            Debug.Log($"Copied: {target.name}");
            
            // Add Copy cost to RAM
            ramSystem.IncrementRam(RamSystem.Ability.Copy);
        }
        
        // Cut
        public void Cut(GameObject target)
        {
            if (target == null) return;

            var col = target.GetComponent<Collider2D>();
            if (col == null) return;

            CleanupOwnedPrototype();
            _copiedSize = col.bounds.size * 0.98f;
            Debug.Log("Size "+ _copiedSize);

            // Prototype to keep in clipboard
            GameObject proto = Instantiate(target);
            proto.name = target.name + "_Proto";
            proto.SetActive(false);
            AuraCleanupUtility.HideAuraInHierarchy(proto);

            _copiedObject = proto;
            _ownsPrototype = true;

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
                _pastePosition = validPos ?? Vector3.zero; // if null -> zero
                
                if (_pastePosition == Vector3.zero)
                {
                    Debug.Log("Can't find valid paste position — all nearby positions are blocked!");
                }
            }
        }
    
        // Search for a valid paste position using a raycast from above
        private Vector3? FindValidPastePosition(Vector3 origin, Vector2 lookDirection, DetectSettings settings)
        {
            if (_copiedObject == null) return null;

            Vector2 size = _copiedSize;
            Vector3 pastePos = origin + (Vector3)(lookDirection.normalized * settings.pasteOffset);

            // Raycast starting pos
            Vector3 rayStart = pastePos + Vector3.up * 10f;

            // Raycast down
            RaycastHit2D hitDown = Physics2D.Raycast(rayStart, Vector2.down, 50f, ~0);
            if (hitDown.collider != null && !hitDown.collider.isTrigger)
                pastePos.y = hitDown.point.y + size.y / 2f;
            else
            {
                // if it doesn't find anything under, it tries above
                RaycastHit2D hitUp = Physics2D.Raycast(pastePos, Vector2.up, 50f, ~0);
                if (hitUp.collider != null && !hitUp.collider.isTrigger)
                    pastePos.y = hitUp.point.y - size.y / 2f;
                else
                    return null; // no available position
            }
            Debug.Log($"Pasted {clone.name} at {pastePosition}");
            
            // Add Paste cost to RAM
            ramSystem.IncrementRam(RamSystem.Ability.Paste);
        }

            // If there is an object near the start of the raycast, don't place anything (solves overlay problem)
            float distance = Vector3.Distance(rayStart, pastePos);
            float minDistance = size.y * 0.5f;
            if (distance < minDistance)
                return null;

            Collider2D[] overlaps = Physics2D.OverlapBoxAll(pastePos, size, 0f);
            bool validPosition = true;

            foreach (Collider2D o in overlaps)
            {
                if (o.isTrigger) continue;
                float topY = o.bounds.max.y + size.y / 2f + 0.01f;
                // Invalidate position
                if (o.bounds.max.y > rayStart.y)
                {
                    validPosition = false;
                    break;
                }
                // TODO
            } //else if (undoneGO.CompareTag("Fallen")) undoneGO.SetActive(true);
            
            // Add Undo cost to RAM
            ramSystem.IncrementRam(RamSystem.Ability.Undo);

                if (topY > pastePos.y)
                { 
                    pastePos.y = topY;  
                }
                   
            }
            if (!validPosition)
            {
                return null;
            }

            return pastePos;
        }
        
        // Paste
        public void Paste(Vector3 origin, Vector2 lookDirection, DetectSettings settings)
        {
            // Find valid position, null -> return
            Vector3? pastePos = FindValidPastePosition(origin, lookDirection, settings);
            if (!pastePos.HasValue) return;

            GameObject clone = Instantiate(_copiedObject, pastePos.Value, Quaternion.identity);
            var capabilities = clone.GetComponent<ClipboardCapabilities>();
            if (capabilities != null) capabilities.canUndo = true;

            clone.name = _copiedObject.name.Replace("_Proto", "") + "_Copy";
            clone.SetActive(true);
            AuraCleanupUtility.RemoveAuraFromHierarchy(clone);

            // Add to undo stack
            _undoSequence.Push(new UndoData(clone, "Pasted"));
            Debug.Log($"Pasted {clone.name} at {pastePos.Value}");
        }

        // Undo
        public void Undo()
        {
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
        }

        private void CleanupOwnedPrototype()
        {
            if (_ownsPrototype && _copiedObject != null)
                Destroy(_copiedObject);

            _ownsPrototype = false;
            _copiedObject = null;
            _copiedSize = Vector2.zero;
        }
    }
}
