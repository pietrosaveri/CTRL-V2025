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

        private void Start()
        {
            if (!playerAbilities)
                playerAbilities = FindFirstObjectByType<PlayerAbilities>();
        }
        
        private void Update()
        {
            if (playerAbilities.CanPerform(ability))
            {
                enabledImage.fillAmount = 1;
                disabledImage.fillAmount = 0;
            }
            else
            {
                enabledImage.fillAmount = 0;
                disabledImage.fillAmount = 1;
            }
        }
    }
}
