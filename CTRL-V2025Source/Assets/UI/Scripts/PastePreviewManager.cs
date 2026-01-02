using ActionController.Scripts;
using ActionController.Settings;
using GameSettings;
using UnityEngine;

namespace UI.Scripts
{
    public class PastePreviewManager : MonoBehaviour
    {
        [SerializeField] private DetectSettings detectSettings;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private PlayerAbilities playerAbilities;
        [SerializeField] private ClipboardSystem clipboardSystem;
        
        [SerializeField] private PauseManager pauseManager;
        
        [SerializeField] private RamSystem ramSystem;

        [SerializeField] private Color previewColor = Color.cyan;
        [SerializeField] private Color blockedColor = Color.red;

        private GameObject _preview;
        private GameObject _lastCopiedObject; // Track last copied object

        private void Awake()
        {
            if (playerTransform == null)
            {
                if (!playerAbilities)
                    playerAbilities = FindFirstObjectByType<PlayerAbilities>();
                
                if (playerAbilities)
                    playerTransform = playerAbilities.transform;
                
                if (!clipboardSystem)
                    clipboardSystem = FindFirstObjectByType<ClipboardSystem>();
            }
            
            _preview = new GameObject("Paste Preview");
        }
        
        private void Update()
        {
            if (PauseManager.IsPaused) return;
            
            // If playerAbilities is missing or disabled, hide preview and return
            if (playerAbilities == null || !playerAbilities.enabled)
            {
                HidePreview();
                _lastCopiedObject = null;
                return;
            }

            bool ctrlHeld = playerAbilities.ShowCtrlOverlay;

            if (
                ctrlHeld &&
                playerAbilities.CanPaste &&
                ramSystem.CanPerform(RamSystem.Ability.Paste)
                )
            {
                GameObject copiedObject = clipboardSystem.CopiedObject;

                if (copiedObject != null)
                {
                    var pasteCheckResult = clipboardSystem.PasteCheckResult;
                    
                    // Check if copied object changed
                    bool objectChanged = copiedObject != _lastCopiedObject;
                    
                    if (objectChanged)
                    {
                        // Destroy the PreviewEffect to force re-initialization with new sprite
                        if (_preview.TryGetComponent(out PreviewEffect oldAura))
                            Destroy(oldAura);
                        
                        _lastCopiedObject = copiedObject;
                    }
                    
                    // Update sprite renderer
                    if (copiedObject.TryGetComponent(out SpriteRenderer originalRenderer))
                    {
                        if (!_preview.TryGetComponent(out SpriteRenderer previewRenderer))
                            previewRenderer = _preview.AddComponent<SpriteRenderer>();

                        previewRenderer.sprite = originalRenderer.sprite;
                        previewRenderer.color = new Color(0f, 0f, 0f, 0f);
                        previewRenderer.sortingLayerID = originalRenderer.sortingLayerID;
                        previewRenderer.sortingOrder = originalRenderer.sortingOrder - 1;
                        previewRenderer.flipX = originalRenderer.flipX;
                        previewRenderer.flipY = originalRenderer.flipY;
                        previewRenderer.drawMode = originalRenderer.drawMode;
                        previewRenderer.size = originalRenderer.size;
                    }

                    _preview.transform.localScale = copiedObject.transform.localScale;
                    _preview.transform.rotation = copiedObject.transform.rotation;
                    _preview.transform.position = pasteCheckResult?.Position ?? Vector3.zero;
                    
                    // Add aura if it doesn't exist (will be recreated after Destroy)
                    if (!_preview.TryGetComponent(out PreviewEffect aura))
                    {
                        aura = _preview.AddComponent<PreviewEffect>();
                    }
                    
                    aura.SetColor(pasteCheckResult is { Blocked: true } ? blockedColor : previewColor);

                    if (pasteCheckResult == null)
                        aura.SetVisible(false);
                    else
                        aura.SetVisible(true);
                }
                else
                {
                    HidePreview();
                    _lastCopiedObject = null;
                }
            }
            else
            {
                HidePreview();
            }
        }

        private void HidePreview()
        {
            if (_preview.TryGetComponent<PreviewEffect>(out PreviewEffect aura))
            {
                aura.SetVisible(false);
            }
        }
    }
}