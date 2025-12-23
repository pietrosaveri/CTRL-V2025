using ActionController.Scripts;
using GameSettings;
using UnityEngine;

namespace UI.Scripts
{
    [RequireComponent(typeof(CanvasGroup))]
    public class CTRLOverlayVisible : MonoBehaviour
    {
        private CanvasGroup canvasGroup;

        [SerializeField] private PlayerAbilities playerAbilities;

        private void Start()
        {
            if (!playerAbilities)
                playerAbilities = FindFirstObjectByType<PlayerAbilities>();
        }
        
        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        private void Update()
        {
            bool isCtrlHeld = playerAbilities.ShowCtrlOverlay;

            canvasGroup.alpha = isCtrlHeld ? 1f : 0f;
        }
    }
}