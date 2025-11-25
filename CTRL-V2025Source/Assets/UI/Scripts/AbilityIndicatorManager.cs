using ActionController.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Scripts
{
    public class AbilityIndicatorManager : MonoBehaviour
    {
        [SerializeField] private PlayerAbilities playerAbilities;
        [SerializeField] private RamSystem.Ability ability;

        [SerializeField] private Image enabledImage;
        [SerializeField] private Image disabledImage;

        [SerializeField] private float fillSpeed = 6f;

        private void Start()
        {
            if (!playerAbilities)
                playerAbilities = FindFirstObjectByType<PlayerAbilities>();
        }

        private void Update()
        {
            bool canPerform = playerAbilities.enabled && playerAbilities.CanPerform(ability);

            // Target values
            float enabledTarget = canPerform ? 1f : 0f;
            float disabledTarget = canPerform ? 0f : 1f;

            // Smooth animation
            enabledImage.fillAmount = Mathf.Lerp(
                enabledImage.fillAmount,
                enabledTarget,
                Time.deltaTime * fillSpeed
            );

            disabledImage.fillAmount = Mathf.Lerp(
                disabledImage.fillAmount,
                disabledTarget,
                Time.deltaTime * fillSpeed
            );
        }
    }
}