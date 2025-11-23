using UnityEngine;

namespace UI.Scripts
{
    [RequireComponent(typeof(CanvasGroup))]
    public class CTRLOverlayVisible : MonoBehaviour
    {
        private CanvasGroup canvasGroup;

        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        private void Update()
        {
            bool isCtrlHeld =
                Input.GetKey(KeyCode.LeftControl) ||
                Input.GetKey(KeyCode.RightControl) ||
                Input.GetKey(KeyCode.LeftCommand) ||
                Input.GetKey(KeyCode.RightCommand);

            canvasGroup.alpha = isCtrlHeld ? 1f : 0f;
        }
    }
}