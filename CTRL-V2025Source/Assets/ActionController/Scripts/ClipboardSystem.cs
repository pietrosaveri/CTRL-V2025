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

    public class ClipboardSystem : MonoBehaviour
    {
        public static ClipboardSystem Instance { get; private set; }

        private GameObject _copiedObject;
        public GameObject copiedObject => _copiedObject;
        private Vector2 _copiedSize;
        private bool _ownsPrototype;
        private Stack<UndoData> _undoSequence = new Stack<UndoData>();
        
        //Todo
        private Vector3 _pastePosition;
        public Vector3 pastePosition => _pastePosition;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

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
        }

        public void Cut(GameObject target)
        {
            if (target == null) return;

            var col = target.GetComponent<Collider2D>();
            if (col == null) return;

            CleanupOwnedPrototype();
            _copiedSize = col.bounds.size * 0.98f;
            Debug.Log("Size "+ _copiedSize);

            GameObject proto = Instantiate(target);
            proto.name = target.name + "_Proto";
            proto.SetActive(false);
            AuraCleanupUtility.HideAuraInHierarchy(proto);

            _copiedObject = proto;
            _ownsPrototype = true;

            GameObject cutObject = Instantiate(target);
            cutObject.name = target.name + "_Undone";
            cutObject.SetActive(false);
            _undoSequence.Push(new UndoData(cutObject, "Cut"));

            Destroy(target);
            Debug.Log($"Cut and copied: {proto.name}");
        }
        
        public void UpdatePastePosition(Vector3 origin, Vector2 lookDirection, DetectSettings settings)
        {
            if (_copiedObject != null)
            {
                // Use cached size instead of accessing potentially inactive collider
                if (_copiedSize == Vector2.zero)
                {
                    Debug.LogWarning("Copied object has no cached size — can't check overlap!");
                    return;
                }
                
                // Try to find a valid position using a search pattern
                Vector3? validPos = FindValidPastePosition(origin, lookDirection, settings);
                _pastePosition = validPos ?? Vector3.zero; // se null, assegna zero
                
                if (_pastePosition == Vector3.zero)
                {
                    Debug.Log("Can't find valid paste position — all nearby positions are blocked!");
                }
            }
        }

        public Vector3? FindValidPastePosition(Vector3 origin, Vector2 lookDirection, DetectSettings settings)
        {
            if (_copiedObject == null) return null;

            Vector2 size = _copiedSize;
            Vector3 pastePos = origin + (Vector3)(lookDirection.normalized * settings.pasteOffset);

            // Punto di partenza del raycast
            Vector3 rayStart = pastePos + Vector3.up * 10f;

            // Raycast verso il basso per trovare terreno o oggetti sotto
            RaycastHit2D hitDown = Physics2D.Raycast(rayStart, Vector2.down, 50f, ~0);
            if (hitDown.collider != null && !hitDown.collider.isTrigger)
                pastePos.y = hitDown.point.y + size.y / 2f;
            else
            {
                // Se non trova nulla sotto, prova verso l’alto
                RaycastHit2D hitUp = Physics2D.Raycast(pastePos, Vector2.up, 50f, ~0);
                if (hitUp.collider != null && !hitUp.collider.isTrigger)
                    pastePos.y = hitUp.point.y - size.y / 2f;
                else
                    return null; // niente dove piazzare
            }

            // Calcola distanza tra inizio raycast e punto finale
            float distance = Vector3.Distance(rayStart, pastePos);
            float minDistance = size.y * 0.5f;
            if (distance < minDistance)
                return null; // troppo vicino, non piazzare

            // Controllo overlap con altri oggetti
            Collider2D[] overlaps = Physics2D.OverlapBoxAll(pastePos, size, 0f);

            bool validPosition = true;

            foreach (Collider2D o in overlaps)
            {
                if (o.isTrigger) continue;

                float topY = o.bounds.max.y + size.y / 2f + 0.01f;

                // Se l'oggetto di fianco è più alto del punto di partenza del ray, invalida la posizione
                if (o.bounds.max.y > rayStart.y)
                {
                    validPosition = false;
                    break;
                }

                if (topY > pastePos.y)
                    pastePos.y = topY;
            }

            if (!validPosition)
                return null;

            return pastePos;
        }





        public void Paste(Vector3 origin, Vector2 lookDirection, DetectSettings settings)
        {
            Vector3? pastePos = FindValidPastePosition(origin, lookDirection, settings);
            if (!pastePos.HasValue) return;

            GameObject clone = Instantiate(_copiedObject, pastePos.Value, Quaternion.identity);
            var capabilities = clone.GetComponent<ClipboardCapabilities>();
            if (capabilities != null) capabilities.canUndo = true;

            clone.name = _copiedObject.name.Replace("_Proto", "") + "_Copy";
            clone.SetActive(true);
            AuraCleanupUtility.RemoveAuraFromHierarchy(clone);

            _undoSequence.Push(new UndoData(clone, "Pasted"));
            Debug.Log($"Pasted {clone.name} at {pastePos.Value}");
        }

        public void Undo()
        {
            if (!_undoSequence.Any()) return;

            UndoData undoData = _undoSequence.Pop();
            if (undoData == null || undoData.obj == null) return;

            if (undoData.actionType == "Pasted")
                Destroy(undoData.obj);
            else if (undoData.actionType == "Cut")
            {
                undoData.obj.transform.position = undoData.originalPosition;
                undoData.obj.transform.rotation = undoData.originalRotation;
                undoData.obj.transform.localScale = undoData.originalScale;
                undoData.obj.SetActive(true);
                AuraCleanupUtility.RemoveAuraFromHierarchy(undoData.obj);
            }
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
                Destroy(_copiedObject);

            _ownsPrototype = false;
            _copiedObject = null;
            _copiedSize = Vector2.zero;
        }
    }
}
