using ActionController.Scripts;
using ActionController.Settings;
using GameSettings;
using UnityEngine;

namespace UI.Scripts
{
    /// <summary>
    /// This script is dedicated to show a preview of where the copied object would be pasted while CTRL is pressed.
    /// </summary>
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

        private void Awake()
        {
            // If not assigned, it finds the player automatically inside the Scene
            if (playerTransform == null)
            {
                if (!playerAbilities)
                    playerAbilities = FindFirstObjectByType<PlayerAbilities>();
                
                if (playerAbilities)
                    playerTransform = playerAbilities.transform;
                
                if (!clipboardSystem)
                    clipboardSystem = FindFirstObjectByType<ClipboardSystem>();
            }
            
            _preview =  new GameObject("Paste Preview");
        }
        
        private void Update()
        {
            if (PauseManager.IsPaused) return;
            
            bool ctrlHeld = Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.Ctrl)) 
                            || Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.CtrlAlternative));

            if (
                ctrlHeld &&
                playerAbilities.CanPaste &&
                ramSystem.CanPerform(RamSystem.Ability.Paste)
                )
            {
                // Retrieve the object from the clipboard
                GameObject copiedObject = clipboardSystem.CopiedObject;

                if (copiedObject != null)
                {
                    var pasteCheckResult = clipboardSystem.PasteCheckResult;
                    
                    // Copies size and property from the original copied object
                    // Check if the copied object has a SpriteRenderer
                    if (copiedObject.TryGetComponent(out SpriteRenderer originalRenderer))
                    {
                        // Get or add a SpriteRenderer on the preview object
                        if (!_preview.TryGetComponent(out SpriteRenderer previewRenderer))
                            previewRenderer = _preview.AddComponent<SpriteRenderer>();

                        // Copy sprite and visual properties
                        previewRenderer.sprite = originalRenderer.sprite;
                        previewRenderer.color = new Color(0f, 0f, 0f, 0f); // Completely transparent
                        previewRenderer.sortingLayerID = originalRenderer.sortingLayerID;
                        previewRenderer.sortingOrder = originalRenderer.sortingOrder - 1; // slightly behind original

                    }

                    _preview.transform.localScale = copiedObject.transform.localScale;
                    
                    // Places it in the paste preview position
                    _preview.transform.position = pasteCheckResult?.Position ?? Vector3.zero;
                    
                    // Add aura if it doesn't already exist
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
                    // Hides the preview if there is no copied object
                    HidePreview();
                }
            }
            else
            {
                // Hides the preview if the Player is not pressing CTRL
                HidePreview();
            }
        }

        // Removes the highlight preview
        private void HidePreview()
        {
            if (_preview.TryGetComponent<PreviewEffect>(out PreviewEffect aura))
            {
                aura.SetVisible(false);
            }
        }
    }
}
