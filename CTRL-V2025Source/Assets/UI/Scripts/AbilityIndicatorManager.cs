using ActionController.Scripts;
using Enemy;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Scripts
{
    public class AbilityIndicatorManager : MonoBehaviour
    {
        [SerializeField] private PlayerAbilities playerAbilities;
        [SerializeField] private RamSystem.Ability ability;
        [SerializeField] private PlayerRemoveBug removeBug;

        [SerializeField] private Color availableColor = new Color(255, 255, 255, 255);
        [SerializeField] private Color unavailableColor = new Color(255, 0, 0, 255);

        [SerializeField] private Image enabledImage;
        [SerializeField] private Image disabledImage;

        [SerializeField] private Image enabledImageBlocked;
        [SerializeField] private Image disabledImageBlocked;

        [SerializeField] private float fillSpeed = 6f;

        private void Start()
        {
            if (!playerAbilities)
                playerAbilities = FindFirstObjectByType<PlayerAbilities>();
            
            if (!removeBug)
                removeBug = FindFirstObjectByType<PlayerRemoveBug>();
        }

        private void Update()
        {
            // Shows or hides the element based on whether the current ability is enabled for this level
            if (CanUseAbility())
                Show();
            else
                Hide();

            
            if (playerAbilities.enabled)
            {
                // Abilities usable
                enabledImage.enabled = true;
                disabledImage.enabled = true;
                enabledImageBlocked.enabled = false;
                disabledImageBlocked.enabled = false;
                
                bool canPerform = playerAbilities.CanPerform(ability);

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
                
                enabledImageBlocked.fillAmount = Mathf.Lerp(
                    enabledImage.fillAmount,
                    enabledTarget,
                    Time.deltaTime * fillSpeed
                );

                disabledImageBlocked.fillAmount = Mathf.Lerp(
                    disabledImage.fillAmount,
                    disabledTarget,
                    Time.deltaTime * fillSpeed
                );
            }
            else
            {
                // Abilities blocked (e.g. a Bug)
                enabledImage.enabled = false;
                disabledImage.enabled = false;
                enabledImageBlocked.enabled = true;
                disabledImageBlocked.enabled = true;

                var spamProgress = removeBug.GetProgress();
                
                // Smooth animation
                enabledImage.fillAmount = Mathf.Lerp(
                    enabledImage.fillAmount,
                    1 - spamProgress,
                    Time.deltaTime * fillSpeed
                );

                disabledImage.fillAmount = Mathf.Lerp(
                    disabledImage.fillAmount,
                    spamProgress,
                    Time.deltaTime * fillSpeed
                );
                
                enabledImageBlocked.fillAmount = Mathf.Lerp(
                    enabledImageBlocked.fillAmount,
                    1 - spamProgress,
                    Time.deltaTime * fillSpeed
                );

                disabledImageBlocked.fillAmount = Mathf.Lerp(
                    disabledImageBlocked.fillAmount,
                    spamProgress,
                    Time.deltaTime * fillSpeed
                );
            }
        }

        private bool CanUseAbility()
        {
            switch (ability)
            {
                case RamSystem.Ability.Copy: return playerAbilities.CanCopy;
                case RamSystem.Ability.Paste: return playerAbilities.CanPaste;
                case RamSystem.Ability.Cut: return playerAbilities.CanCut;
                case RamSystem.Ability.Undo: return playerAbilities.CanUndo;
                default: return false;
            }
        }
        
        void Hide()
        {
            foreach (Transform child in transform)
            {
                child.gameObject.SetActive(false);
            }
        }

        void Show()
        {
            foreach (Transform child in transform)
            {
                child.gameObject.SetActive(true);
            }
        }

    }
}