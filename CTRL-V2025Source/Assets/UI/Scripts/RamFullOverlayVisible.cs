using ActionController.Scripts;
using UnityEngine;

namespace UI.Scripts
{
    public class RamFullOverlayVisible : MonoBehaviour
    {
        [SerializeField] private ScreenOverlayFade overlayFade;
        private PlayerAbilities playerAbilities;

        private bool isVisible;

        private void Awake()
        {
            if (!overlayFade)
                overlayFade = GetComponent<ScreenOverlayFade>();
        }

        private void Start()
        {
            if (!playerAbilities)
                playerAbilities = FindFirstObjectByType<PlayerAbilities>();

            isVisible = false;
        }

        private void Update()
        {
            if (!playerAbilities || !overlayFade)
                return;

            bool shouldBeVisible = playerAbilities.enabled && playerAbilities.clipboardSystem.RamSystem.IsCritical;

            if (shouldBeVisible == isVisible)
                return;

            if (shouldBeVisible)
                overlayFade.FadeIn();
            else
                overlayFade.FadeOut();

            isVisible = shouldBeVisible;
        }
    }
}