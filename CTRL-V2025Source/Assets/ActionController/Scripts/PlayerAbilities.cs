using ActionController.Scripts;
using ActionController.Settings;
using UnityEngine;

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
                // Update copy target
                _copyTarget = DetectUtils.FindCopyableInView(transform.position, _lookDirection, detectSettings);
                // Update paste preview position
                var startingPosition = transform.position + (Vector3)(_lookDirection * detectSettings.pasteOffset);
                clipboardSystem.UpdatePastePosition(startingPosition);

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

        // A function that handles the Copy Ability (CTRL-C)
        private void TryCopy()
        {
            if (_copyTarget)
                clipboardSystem.Copy(_copyTarget);
            else
                Debug.Log("No copyable object in view");
        }

        // A function that handles the Paste Ability (CTRL-V)
        private void TryPaste()
        {
            clipboardSystem.Paste();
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


        #region Gizmo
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
        #endregion
    }

}
