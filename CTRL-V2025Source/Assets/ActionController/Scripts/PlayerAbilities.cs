using System;
using ActionController.Scripts;
using ActionController.Settings;
using UnityEngine;
using UI.Scripts;

namespace ActionController.Scripts
{
    /// <summary>
    /// This script is dedicated to receiving and handling the inputs for the CTRL Abilities
    /// </summary>
    public class PlayerAbilities : MonoBehaviour
    {
        // Actions script
        [SerializeField] private ClipboardSystem clipboardSystem;
        [SerializeField] private DetectSettings detectSettings;
        [SerializeField] private CopyHighlightManager highlightManager;

        // Actions
        [SerializeField] private KeyCode ctrlKey = KeyCode.LeftControl;
        [SerializeField] private KeyCode cmdKey = KeyCode.LeftCommand;
        [SerializeField] private KeyCode copyKey = KeyCode.C;
        [SerializeField] private KeyCode pasteKey = KeyCode.V;
        [SerializeField] private KeyCode cutKey = KeyCode.X;
        [SerializeField] private KeyCode undoKey = KeyCode.Z;

        // Current facing/look direction
        private Vector2 _lookDirection = Vector2.right;
        // Targets
        private GameObject _copyTarget;

        public bool CanUseAbilities { get; private set; }

        private void Start()
        {
            CanUseAbilities = true;
        }

        private void Awake()
        {
            // Find components if not assigned
            if (clipboardSystem == null)
                clipboardSystem = FindFirstObjectByType<ClipboardSystem>();
            
            if (highlightManager == null)
                highlightManager = FindFirstObjectByType<CopyHighlightManager>();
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
                // Update copy target
                _copyTarget = DetectUtils.FindCopyableInView(transform.position, _lookDirection, detectSettings);
                // Update paste preview position
                clipboardSystem.UpdatePastePosition(transform.position, _lookDirection, detectSettings);

                // 2nd key
                if (copy) TryCopy();
                if (paste) TryPaste();
                if (cut) TryCut();
                if (undo) TryUndo();
            }

            // Look direction
            Vector2 inputDir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (inputDir != Vector2.zero)
                _lookDirection = inputDir.normalized;
        }

        // Handles Copy Ability (CTRL-C)
        private void TryCopy()
        {
            if (!CanUseAbilities)
            {
                Debug.Log("Can't use abilities right now...");
                return;
            }
            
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
            if (!CanUseAbilities)
            {
                Debug.Log("Can't use abilities right now...");
                return;
            }
            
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
            if (!CanUseAbilities)
            {
                Debug.Log("Can't use abilities right now...");
                return;
            }
            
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
            if (!CanUseAbilities)
            {
                Debug.Log("Can't use abilities right now...");
                return;
            }
            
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
            return CanUseAbilities && clipboardSystem.CanPerform(ability);
        }
    }

}
