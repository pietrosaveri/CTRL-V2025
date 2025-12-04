using System;
using ActionController.Scripts;
using ActionController.Settings;
using GameSettings;
using TarodevController;
using UnityEngine;
using UI.Scripts;

namespace ActionController.Scripts
{
    /// <summary>
    /// This script is dedicated to receiving and handling the inputs for the CTRL Abilities
    /// </summary>
    public class PlayerAbilities : MonoBehaviour
    {
        [SerializeField] private PlayerController playerController;
        
        // Actions script
        [SerializeField] private ClipboardSystem clipboardSystem;
        [SerializeField] private DetectSettings detectSettings;
        [SerializeField] private CopyHighlightManager highlightManager;
        
        // Usable Abilities
        [SerializeField] private bool canCopy = true;
        [SerializeField] private bool canPaste = true;
        [SerializeField] private bool canCut = true;
        [SerializeField] private bool canUndo = true;

        public bool CanCopy => canCopy;
        public bool CanPaste => canPaste;
        public bool CanCut => canCut;
        public bool CanUndo => canUndo;

        // Current facing/look direction
        private Vector2 _lookDirection = Vector2.right;

        // Targets
        private GameObject _copyTarget;

        private void Awake()
        {
            // Find components if not assigned
            if (!playerController)
                playerController = FindFirstObjectByType<PlayerController>();
            
            if (clipboardSystem == null)
                clipboardSystem = FindFirstObjectByType<ClipboardSystem>();

            if (highlightManager == null)
                highlightManager = FindFirstObjectByType<CopyHighlightManager>();
        }

        // Checks input
        private void Update()
        {
            // Requires a prolonged press.
            bool ctrlHeld = Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.Ctrl)) 
                            || Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.CtrlAlternative));

            bool copy = Input.GetKeyDown(KeyBindingsManager.Instance.GetKey(PlayerAction.Copy));
            bool paste = Input.GetKeyDown(KeyBindingsManager.Instance.GetKey(PlayerAction.Paste));
            bool cut = Input.GetKeyDown(KeyBindingsManager.Instance.GetKey(PlayerAction.Cut));
            bool undo = Input.GetKeyDown(KeyBindingsManager.Instance.GetKey(PlayerAction.Undo));

            if (ctrlHeld)
            {
                // Update copy target
                _copyTarget = DetectUtils.FindCopyableInView(transform.position, _lookDirection, detectSettings);
                // Update paste preview position
                clipboardSystem.UpdatePastePosition(transform.position, _lookDirection, detectSettings);

                // 2nd key
                if (canCopy && copy) TryCopy();
                if (canPaste && paste) TryPaste();
                if (canCut && cut) TryCut();
                if (canUndo && undo) TryUndo();
            }

            // Look direction
            Vector2 inputDir = playerController.FrameInput; // <-- your processed input
            if (inputDir != Vector2.zero)
                _lookDirection = inputDir.normalized;

        }

        // Handles Copy Ability (CTRL-C)
        private void TryCopy()
        {
            if (_copyTarget == null)
            {
                Debug.Log("No copyable object in view");
                return;
            }

            var caps = GetCapabilities(_copyTarget);
            if (caps != null)
            {
                if (!caps.canCopy)
                {
                    Debug.Log("Target cannot be copied");
                    return;
                }
            } 
            else
            {
                Debug.Log("Capabilities not assigned to object");
                return;
            }

            clipboardSystem.Copy(_copyTarget);
        }

        // Handles Paste Ability (CTRL-V)
        private void TryPaste()
        {
            if (clipboardSystem.CopiedObject == null)
            {
                Debug.Log("Nothing to paste");
                return;
            }

            clipboardSystem.Paste(transform.position, _lookDirection, detectSettings);
        }


        // Handles Cut Ability (CTRL-X)
        private void TryCut()
        {
            if (_copyTarget == null)
            {
                Debug.Log("No cuttable object in view");
                return;
            }

            var caps = GetCapabilities(_copyTarget);
            if (caps != null && !caps.canCut)
            {
                Debug.Log("Target cannot be cut");
                return;
            }

            clipboardSystem.Cut(_copyTarget);
        }

        // Handles Undo Ability (CTRL-Z)
        private void TryUndo()
        {
            clipboardSystem.Undo();
        }

        // Find capability component on the root or current object
        private ClipboardCapabilities GetCapabilities(GameObject go)
        {
            if (go == null) return null;
            var caps = go.GetComponent<ClipboardCapabilities>();
            if (caps != null) return caps;
            return go.transform.root.GetComponent<ClipboardCapabilities>();
        }

        #region Gizmo

        //**************************************************************************************************************
        // Gizmo
        //**************************************************************************************************************
        private void OnDrawGizmosSelected()
        {
            // Detection radius: cyan circle
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, detectSettings.viewDistance);

            // View cone: yellow cone
            Gizmos.color = new Color(1f, 1f, 0f, 0.25f); // semi-transparent yellow
            DrawViewCone(transform.position, _lookDirection, detectSettings.viewAngle, detectSettings.viewDistance);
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

        //**************************************************************************************************************

        #endregion

        public bool CanPerform(RamSystem.Ability ability)
        {
            return clipboardSystem.CanPerform(ability);
        }
    }

}
