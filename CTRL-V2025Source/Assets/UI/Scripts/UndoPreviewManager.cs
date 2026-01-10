using System.Collections.Generic;
using System.Linq;
using ActionController.Scripts;
using ActionController.Settings;
using Events_CTRLV;
using GameSettings;
using UnityEngine;

namespace UI.Scripts
{
    /// <summary>
    /// This script is dedicated to highlighting undo-able objects when CTRL is held
    /// </summary>
    public class UndoPreviewManager : MonoBehaviour
    {
        [SerializeField] private ClipboardSystem clipboardSystem;
        [SerializeField] private RamSystem ramSystem;
        [SerializeField] private PlayerAbilities playerAbilities;
        [SerializeField] private PauseManager pauseManager;

        [SerializeField] private Color highlightColor = new Color(1f, 0.92f, 0.23f, 0.6f);

        [SerializeField] private bool showAll = false;
        [SerializeField] private int showLast = 3;
        
        // Targets
        private Stack<UndoData> undoStack = new Stack<UndoData>();
        //private Stack<GameObject> dummies = new Stack<GameObject>();
        
        private readonly Dictionary<GameObject, GameObject> dummies = new();
        
        private bool previewsActive = false;

        private void Update()
        {
            if (PauseManager.IsPaused) return;
                
            // If playerAbilities is missing or disabled, hide all undo previews
            if (playerAbilities == null || !playerAbilities.enabled)
            {
                if (previewsActive)
                {
                    DeleteDummies();
                    previewsActive = false;
                }
                return;
            }

            bool ctrlHeld = playerAbilities.ShowCtrlOverlay;
            bool canUndo = ramSystem.CanPerform(RamSystem.Ability.Undo);

            var undoSequence = clipboardSystem.UndoSequence;
            
            if (ctrlHeld && canUndo)
            {
                previewsActive = true;
                SyncDummiesWithUndoList(undoSequence);
            }
            else if (previewsActive)
            {
                previewsActive = false;
                DeleteDummies();
            }
        }

        
        private void SyncDummiesWithUndoList(IEnumerable<UndoData> undoSequence)
        {
            // Slice according to showAll / showLast
            List<UndoData> list = new List<UndoData>(undoSequence);
            IEnumerable<UndoData> relevantUndoSequence = showAll 
                ? list 
                : list.GetRange(0, Mathf.Min(showLast, list.Count));

            HashSet<GameObject> currentUndoObjects = new();
            foreach (var undo in relevantUndoSequence)
                currentUndoObjects.Add(undo.obj);

            // Clean up null entries in dictionary
            var keys = new List<GameObject>(dummies.Keys);
            foreach (var key in keys)
                if (dummies[key] == null)
                    dummies.Remove(key);

            // Add or update dummies
            foreach (var realObj in currentUndoObjects)
            {
                // If the real object was destroyed, remove its dummy
                if (realObj == null)
                {
                    if (dummies.ContainsKey(realObj))
                    {
                        if (dummies[realObj] != null)
                            Destroy(dummies[realObj]);
                        dummies.Remove(realObj);
                    }
                    continue;
                }

                if (!dummies.TryGetValue(realObj, out var dummy) || dummy == null)
                {
                    dummy = CreateDummy(realObj);

                    // CreateDummy may return null if realObj was destroyed mid-frame
                    if (dummy == null)
                        continue;

                    dummies[realObj] = dummy;
                }
                else
                {
                    // Also protect against dummy being destroyed
                    if (dummy == null)
                    {
                        dummies.Remove(realObj);
                        continue;
                    }

                    // Safe update
                    dummy.transform.position = realObj.transform.position;
                }
            }


            if (playerAbilities.CanUndo)
            {

                // Update aura opacity based on stack order (newest element is brightest)
                int total = relevantUndoSequence.Count();
                int index = 0;
                foreach (var undo in relevantUndoSequence.Reverse()) // <-- reverse iteration
                {
                    var realObj = undo.obj;

                    float t = (float)(index + 1) / total;
                    float opacity = Mathf.Pow(t, 3) * highlightColor.a;
                    opacity = Mathf.Max(opacity, 0.1f);

                    if (dummies.TryGetValue(realObj, out var dummy) && dummy != null)
                    {
                        if (!dummy.TryGetComponent(out AuraEffect aura))
                            aura = dummy.AddComponent<AuraEffect>();

                        Color c = highlightColor;
                        c.a = opacity;
                        aura.SetColor(c);
                        aura.SetVisible(playerAbilities.CanUndo);
                    }

                    index++;
                }
            }

            // Remove stale dummies
            List<GameObject> toRemove = new();
            foreach (var key in dummies.Keys)
                if (!currentUndoObjects.Contains(key))
                    toRemove.Add(key);

            foreach (var key in toRemove)
            {
                Destroy(dummies[key]);
                dummies.Remove(key);
            }
        }
        
        private GameObject CreateDummy(GameObject realObj)
        {
            if (realObj == null)
                return null;
            var dummyObj = Instantiate(realObj);
            dummyObj.name = realObj.name + "_Preview";

            // Special case: Capacitor
            var capacitor = dummyObj.GetComponent<Environment.Capacitor.Capacitor>();
            if (capacitor)
            {
                capacitor.Disable();
            }
            
            // Special case: Falling Platform
            var fallingPlatform = dummyObj.GetComponent<PlatformFalling>();
            if (fallingPlatform)
                Destroy(fallingPlatform);

            var explosionRadius = dummyObj.GetComponent<CircleCollider2D>();
            if (explosionRadius)
                explosionRadius.enabled = false;

            // Sprite invisible
            if (dummyObj.TryGetComponent<SpriteRenderer>(out var sr))
            {
                sr.color = new Color(0f, 0f, 0f, 0f);
                sr.sortingOrder = sr.sortingOrder - 1;
            }

            // Colliders
            var hasTriggerCollider = false;
            var colliders = dummyObj.GetComponents<Collider2D>();
            foreach (var col in colliders)
                if (!col.isTrigger)
                    Destroy(col);
                else
                    hasTriggerCollider = true;
            
            // Add a trigger collider so that it can be found by FindPastePosition
            if (!hasTriggerCollider)
            {
                var collider = dummyObj.AddComponent<BoxCollider2D>();
                collider.isTrigger = true;
                collider.usedByComposite = false;
                collider.enabled = true;
            }

            //dummyObj.layer = LayerMask.NameToLayer("NoPasteOver");
            dummyObj.transform.position = realObj.transform.position;
            dummyObj.transform.localScale = realObj.transform.localScale;

            // Aura
            HighlightTarget(dummyObj, true);
            dummyObj.SetActive(true);
            return dummyObj;
        }
        
        private void DeleteDummies()
        {
            foreach (var item in dummies)
            {
                Destroy(item.Value);
            }
        }

        private void HighlightTarget(GameObject target, bool enable)
        {
            if (target != null)
            {
                if (enable)
                {
                    // Add aura if it doesn't already exist
                    if (!target.TryGetComponent(out AuraEffect aura))
                        aura = target.AddComponent<AuraEffect>();
                    aura.SetColor(highlightColor);
                    aura.SetVisible(playerAbilities.CanUndo);
                }
                else
                {
                    // Remove aura when deselecting
                    if (target.TryGetComponent(out AuraEffect aura))
                        Destroy(aura);
                }
            }
        }
    }
}
