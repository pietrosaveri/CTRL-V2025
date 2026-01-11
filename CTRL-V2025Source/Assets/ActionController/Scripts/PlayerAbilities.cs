using System;
using ActionController.Scripts;
using ActionController.Settings;
using GameManagement.Audio;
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
        [SerializeField] public ClipboardSystem clipboardSystem { get; private set; }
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
        public GameObject CopyTarget { get; private set; }
        
        // Tracks whether the CTRL-based overlay/feature is active
        private bool _showCtrlOverlay;
        public bool ShowCtrlOverlay => _showCtrlOverlay;

        // Tracks toggle state if toggle mode is enabled
        private bool _ctrlToggleActive;

        // Optional: cache previous frame for detecting key down
        private bool _prevCtrlState;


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
            var keyBindingsManager = KeyBindingsManager.Instance;
            KeyCode ctrlKey = keyBindingsManager.GetKey(PlayerAction.Ctrl);
            KeyCode altCtrlKey = keyBindingsManager.GetKey(PlayerAction.CtrlAlternative);

            // -------------------------------
            // CTRL overlay handling (toggle or continuous)
            // -------------------------------
            if (keyBindingsManager.isCtrlToggle)
            {
                // Only toggle on key press (GetKeyDown) for either key
                if (Input.GetKeyDown(ctrlKey) || Input.GetKeyDown(altCtrlKey))
                {
                    _ctrlToggleActive = !_ctrlToggleActive; // flip toggle state
                }

                // Overlay follows the toggle state
                _showCtrlOverlay = _ctrlToggleActive;
            }
            else
            {
                // Continuous mode: overlay active while either key is held
                _showCtrlOverlay = Input.GetKey(ctrlKey) || Input.GetKey(altCtrlKey);
            }

            // -------------------------------
            // CTRL abilities
            // -------------------------------
            if (_showCtrlOverlay)
            {
                // Update copy target & paste preview
                CopyTarget = DetectUtils.FindCopyableInView(transform.position, _lookDirection, detectSettings);
                clipboardSystem.UpdatePastePosition(transform.position, _lookDirection, detectSettings);

                // Detect secondary keys for actions
                if (canCopy && Input.GetKeyDown(keyBindingsManager.GetKey(PlayerAction.Copy))) TryCopy();
                if (canPaste && Input.GetKeyDown(keyBindingsManager.GetKey(PlayerAction.Paste))) TryPaste();
                if (canCut && Input.GetKeyDown(keyBindingsManager.GetKey(PlayerAction.Cut))) TryCut();
                if (canUndo && Input.GetKeyDown(keyBindingsManager.GetKey(PlayerAction.Undo))) TryUndo();
            }

            // -------------------------------
            // Update look direction
            // -------------------------------
            Vector2 inputDir = playerController.FrameInput; 
            if (inputDir != Vector2.zero)
                _lookDirection = inputDir.normalized;
        }

        // Handles Copy Ability (CTRL-C)
        private void TryCopy()
        {
            if (CopyTarget == null)
            {
                Debug.Log("No copyable object in view");
                return;
            }

            var caps = GetCapabilities(CopyTarget);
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

            clipboardSystem.Copy(CopyTarget);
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
            if (CopyTarget == null)
            {
                Debug.Log("No cuttable object in view");
                return;
            }

            var caps = GetCapabilities(CopyTarget);
            if (caps != null && !caps.canCut)
            {
                Debug.Log("Target cannot be cut");
                return;
            }

            clipboardSystem.Cut(CopyTarget);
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
            Gizmos.DrawWireSphere(transform.position + new Vector3(0f, detectSettings.detectionVerticalOffset, 0f), detectSettings.viewDistance);

            // View cone: yellow cone
            Gizmos.color = new Color(1f, 1f, 0f, 0.25f); // semi-transparent yellow
            DrawViewCone(transform.position + new Vector3(0f, detectSettings.detectionVerticalOffset, 0f), _lookDirection, detectSettings.viewAngle, detectSettings.viewDistance);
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
