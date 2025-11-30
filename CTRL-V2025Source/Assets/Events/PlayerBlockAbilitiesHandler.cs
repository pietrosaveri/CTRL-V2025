using ActionController.Scripts;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Events
{
    public class PlayerBlockAbilitiesHandler : MonoBehaviour
    {
        [Header("Events")]
        [SerializeField] private UnityEvent onPlayerBlockAbilities;
        
        [SerializeField] private PlayerAbilities playerAbilities;
        
        [SerializeField] private GameObject parasiteSprite;
        

        // Called by enemies
        public void TriggerBlockAbilities()
        {
            Debug.Log("Player abilities blocked");
            onPlayerBlockAbilities?.Invoke();
        }
        
        public void BlockAbilities()
        {
            parasiteSprite.SetActive(true);
            Debug.Log("Abilities blocked");
            playerAbilities.enabled = false;
        }
    }
}