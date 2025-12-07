using ActionController.Scripts;
using UnityEngine;

namespace Events_CTRLV
{
    public class PlayerBlockAbilitiesHandler : MonoBehaviour
    {
        [SerializeField] private PlayerAbilities playerAbilities;

        public void BlockAbilities()
        {
            if (playerAbilities != null)
            {
                Debug.Log("Player abilities blocked via EventChannel.");
                playerAbilities.enabled = false;
            }
        }
    }
}