using ActionController.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Scripts
{
    public class UIClipboardPreview : MonoBehaviour
    {
        // The Clipboard System component that holds the current clipboard
        [SerializeField] private ClipboardSystem clipboard;
        // The Image responsible fot the Preview sprite
        [SerializeField] private Image preview;

        private void Update()
        {
            var copiedObject = clipboard.CopiedObject;

            if (copiedObject != null)
            {
                var srcRenderer = copiedObject.GetComponentInChildren<SpriteRenderer>();
                if (srcRenderer != null)
                {
                    preview.sprite = srcRenderer.sprite;
                    preview.color = srcRenderer.color;
                    preview.enabled = true;
                
                    // ---------- TEMPORARY ----------
                    // Since we are using Unity's Square as sprites, we need to preserve the aspect ratio
                    // and scale of the objects we copy.
                    // This will most likely NOT be needed once we have actual image sprites, since
                    // each of them will have its own aspect ratio and we won't use the transform values anymore.
                    var scale = copiedObject.transform.localScale * 0.5f;
                    preview.rectTransform.localScale = new Vector3(scale.x, scale.y, 1f);
                }
            }
            else
            {
                preview.sprite = null;
                preview.enabled = false;
            }
        }
    }
}
