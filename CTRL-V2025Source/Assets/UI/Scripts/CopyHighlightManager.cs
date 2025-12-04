using ActionController.Scripts;
using ActionController.Settings;
using GameSettings;
using UnityEngine;

namespace UI.Scripts
{
    /// <summary>
    /// This script is dedicated to highlighting copyable objects when CTRL is held
    /// </summary>
    public class CopyHighlightManager : MonoBehaviour
    {
        [SerializeField] private DetectSettings detectSettings;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private ScreenOverlayFade overlayFade;
        
        [SerializeField] private RamSystem ramSystem;
        [SerializeField] private PlayerAbilities playerAbilities;

        // A Bool specifying if the overlay is currently visible or not
        private bool _overlayVisible;

        // Current facing/look direction
        private Vector2 _lookDirection = Vector2.right;
        // Targets
        private GameObject _currentTarget;

        /// <summary>
        /// Publicly accessible current target for other systems (e.g., PlayerAbilities)
        /// </summary>
        public GameObject CurrentTarget => _currentTarget;

        private void Awake()
        {
            // If not initialized, find it
            if (!playerAbilities)
                playerAbilities = FindFirstObjectByType<PlayerAbilities>();
            
            if (!playerTransform)
                playerTransform = playerAbilities.transform;
        }
        
        private void Update()
        {
            bool ctrlHeld = Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.Ctrl)) 
                            || Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.CtrlAlternative));

            if (
                playerAbilities && 
                playerAbilities.enabled &&
                (playerAbilities.CanCopy || playerAbilities.CanCut) && 
                ctrlHeld && 
                ramSystem.CanPerform(RamSystem.Ability.Copy )
            )
            {
                GameObject newTarget = DetectUtils.FindCopyableInView(playerTransform.position, _lookDirection, detectSettings);

                if (newTarget != _currentTarget)
                {
                    if (_currentTarget) 
                        HighlightTarget(_currentTarget, false);

                    _currentTarget = newTarget;

                    if (_currentTarget) 
                        HighlightTarget(_currentTarget, true);
                }

                // Show the overlay (if not already shown)
                if (!_overlayVisible)
                {
                    overlayFade.FadeIn();
                    _overlayVisible = true;
                }
            }
            else
            {
                // Hide the overlay (if not already hidden)
                if (_overlayVisible)
                {
                    overlayFade.FadeOut();
                    _overlayVisible = false;
                }

                if (_currentTarget)
                {
                    HighlightTarget(_currentTarget, false);
                    _currentTarget = null;
                }
            }

            // Look direction
            Vector2 inputDir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (inputDir != Vector2.zero)
                _lookDirection = inputDir.normalized;
        }

        private void HighlightTarget(GameObject target, bool enable)
        {
            if (target)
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
