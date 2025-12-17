using System.Collections;
using ActionController.Scripts;
using Enemy;
using GameSettings;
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
        
        private bool isPressAnimating;

        private void Start()
        {
            if (!playerAbilities)
                playerAbilities = FindFirstObjectByType<PlayerAbilities>();
            
            if (!removeBug)
                removeBug = FindFirstObjectByType<PlayerRemoveBug>();
        }

        private void Update()
        {
            bool ctrlHeld = Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.Ctrl)) 
                            || Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.CtrlAlternative));

            bool copy = Input.GetKeyDown(KeyBindingsManager.Instance.GetKey(PlayerAction.Copy));
            bool paste = Input.GetKeyDown(KeyBindingsManager.Instance.GetKey(PlayerAction.Paste));
            bool cut = Input.GetKeyDown(KeyBindingsManager.Instance.GetKey(PlayerAction.Cut));
            bool undo = Input.GetKeyDown(KeyBindingsManager.Instance.GetKey(PlayerAction.Undo));
            
            
            if (ctrlHeld && !isPressAnimating)
            {
                // 2nd key
                if (copy && ability == RamSystem.Ability.Copy) StartCoroutine(Click());
                if (paste && ability == RamSystem.Ability.Paste) StartCoroutine(Click());
                if (cut && ability == RamSystem.Ability.Cut) StartCoroutine(Click());
                if (undo && ability == RamSystem.Ability.Undo) StartCoroutine(Click());
            }
            
            if (isPressAnimating) return;
            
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

        IEnumerator Click()
        {
            isPressAnimating = true;

            // Show pressed state (disabled sprite)
            enabledImage.gameObject.SetActive(false);
            disabledImage.gameObject.SetActive(true);

            yield return new WaitForSeconds(0.1f);

            isPressAnimating = false;
        }
        

    }
}