using GameSettings;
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
                Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.Ctrl)) ||
                Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.CtrlAlternative));

            canvasGroup.alpha = isCtrlHeld ? 1f : 0f;
        }
    }
}