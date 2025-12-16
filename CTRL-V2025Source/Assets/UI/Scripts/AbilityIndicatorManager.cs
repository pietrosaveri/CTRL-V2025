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
        [SerializeField] private Image enabledImage;
        [SerializeField] private Image disabledImage;

        private void Start()
        {
            if (!playerAbilities)
                playerAbilities = FindFirstObjectByType<PlayerAbilities>();
            
            if (!removeBug)
                removeBug = FindFirstObjectByType<PlayerRemoveBug>();
        }

        private void Update()
        {
            // Show / hide entire indicator based on level availability
            if (CanUseAbility())
                Show();
            else
                Hide();

            // If abilities are globally enabled
            if (playerAbilities.enabled)
            {
                bool canPerform = playerAbilities.CanPerform(ability);

                enabledImage.gameObject.SetActive(canPerform);
                disabledImage.gameObject.SetActive(!canPerform);
            }
            else
            {
                // Abilities blocked (e.g. Bug state)
                enabledImage.gameObject.SetActive(false);
                disabledImage.gameObject.SetActive(true);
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