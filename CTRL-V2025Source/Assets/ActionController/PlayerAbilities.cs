using UnityEngine;

namespace ActionController
{
    /// <summary>
    /// This script is dedicated to receiving and handling the inputs for the CTRL Abilities
    /// </summary>
    public class PlayerAbilities : MonoBehaviour
    {
        // Actions script
        [SerializeField] private ClipboardSystem clipboardSystem;

        // Actions
        [SerializeField] private KeyCode ctrlKey = KeyCode.LeftControl;
        [SerializeField] private KeyCode cmdKey = KeyCode.LeftCommand;
        [SerializeField] private KeyCode copyKey = KeyCode.C;
        [SerializeField] private KeyCode pasteKey = KeyCode.V;
        [SerializeField] private KeyCode cutKey = KeyCode.X;
        [SerializeField] private KeyCode undoKey = KeyCode.Z;

        // Copy detection
        [SerializeField] private float viewDistance = 5f;
        [SerializeField] private float viewAngle = 45f;
        [SerializeField] private LayerMask copyableMask;
        [SerializeField] private float pasteOffset = 2f;
        
        // Overlay in UI to display Targets
        [SerializeField] private ScreenOverlayFade overlayFade;
        // A Bool specifying if the overlay is currently visible or not
        private bool _overlayVisible = false;

        // Current facing/look direction
        private Vector2 _lookDirection = Vector2.right;
        
        // Targets
        private GameObject _copyTarget = null;

        private void Awake()
        {
            if (clipboardSystem == null)
                clipboardSystem = gameObject.AddComponent<ClipboardSystem>();
        }

        // Checks input
        private void Update()
        {
            // Requires a prolonged press.
            bool ctrlHeld = Input.GetKey(ctrlKey) || Input.GetKey(cmdKey);

            bool copy = Input.GetKeyDown(copyKey);
            bool paste = Input.GetKeyDown(pasteKey);
            bool cut = Input.GetKeyDown(cutKey);
            bool undo = Input.GetKeyDown(undoKey);

            if (ctrlHeld)
            {
                // CTRL is pressed
                
                // Find the current target in view
                GameObject newTarget = FindCopyableInView();

                // Handle target transitions
                if (newTarget != _copyTarget)
                {
                    // Unhighlight the previous target (if any)
                    if (_copyTarget != null)
                        HighlightTarget(_copyTarget, false);

                    // Update and highlight the new target (if any)
                    _copyTarget = newTarget;
                    if (_copyTarget != null)
                        HighlightTarget(_copyTarget, true);
                }


                
                // Show the overlay (if not already shown)
                if (!_overlayVisible)
                {
                    overlayFade.FadeIn();
                    _overlayVisible = !_overlayVisible;
                }

                // 2nd key
                if (copy) TryCopy();
                else if (paste) TryPaste();
                else if (cut) TryCut();
                else if (undo) TryUndo();
            }
            else
            {
                // Hide the overlay (if not already hidden)
                if (_overlayVisible)
                {
                    overlayFade.FadeOut();
                    _overlayVisible = !_overlayVisible;
                }

                if (_copyTarget != null)
                {
                    HighlightTarget(_copyTarget, false);
                }

                _copyTarget = null;
            }

            // Look direction
            Vector2 inputDir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (inputDir != Vector2.zero)
                _lookDirection = inputDir.normalized;
        }

        // A function that handles the Copy Ability (CTRL-C)
        private void TryCopy()
        {
            if (_copyTarget)
            {
                clipboardSystem.Copy(_copyTarget);
            }
            else
            {
                Debug.Log("No copyable object in view");
            }
        }

        // A function that handles the Paste Ability (CTRL-V)
        private void TryPaste()
        {
            Vector3 pastePos = transform.position + (Vector3)(_lookDirection * pasteOffset);
            clipboardSystem.Paste(pastePos);
        }

        // A function that handles the Cut Ability (CTRL-X)
        private void TryCut()
        {
            print("Cut!");
            // TODO: Implement cut
        }

        // A function that handles the Undo Ability (CTRL-Z)
        private void TryUndo()
        {
            print("Undone!");
            // TODO: Implement undo
        }

        private GameObject FindCopyableInView()
        {
            // Check only copyableMask layer
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, viewDistance, copyableMask);

            GameObject nearest = null;
            float bestDist = Mathf.Infinity;

            foreach (var hit in hits)
            {
                Vector2 dirToObj = (hit.transform.position - transform.position).normalized;
                float angle = Vector2.Angle(_lookDirection, dirToObj);

                // Check obj in field of view
                if (angle < viewAngle / 2f)
                {
                    float dist = Vector2.Distance(hit.transform.position, transform.position);
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        nearest = hit.gameObject;
                        
                    }
                }
            }

            return nearest;
        }

        #region Gizmo
        private void OnDrawGizmosSelected()
        {
            // Detection radius: cyan circle
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, viewDistance);

            // View cone: yellow cone
            Gizmos.color = new Color(1f, 1f, 0f, 0.25f); // semi-transparent yellow
            DrawViewCone(transform.position, _lookDirection, viewAngle, viewDistance);
        }

        // Draw cone
        private void DrawViewCone(Vector3 origin, Vector2 direction, float angle, float distance)
        {
            float halfAngle = angle / 2f;

            Vector2 rightBoundary = Quaternion.Euler(0, 0, -halfAngle) * direction;
            Vector2 leftBoundary = Quaternion.Euler(0, 0, halfAngle) * direction;

            Gizmos.DrawLine(origin, origin + (Vector3)(rightBoundary * distance));
            Gizmos.DrawLine(origin, origin + (Vector3)(leftBoundary * distance));

            int segments = 20;
            for (int i = 0; i <= segments; i++)
            {
                float t = i / (float)segments;
                float currentAngle = -halfAngle + t * angle;
                Vector2 dir = Quaternion.Euler(0, 0, currentAngle) * direction;
                Gizmos.DrawLine(origin, origin + (Vector3)(dir * distance));
            }
        }
        #endregion
        
        private void HighlightTarget(GameObject target, bool enable)
        {
            if (target != null)
            {
                if (enable)
                {
                    // Add aura if it doesn't already exist
                    if (!target.TryGetComponent(out AuraEffect aura))
                        aura = target.AddComponent<AuraEffect>();

                    aura.SetVisible(true);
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
