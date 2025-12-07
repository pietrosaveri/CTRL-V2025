using UnityEngine;

namespace Events_CTRLV
{
    /// <summary>
    /// Detects when the Player enters the trigger and raises the event channel.
    /// Attach this to enemies or hazards.
    /// </summary>
    public class PlayerTouchTrigger : MonoBehaviour
    {
        [Header("Event Channel")]
        [SerializeField] private Events_CTRLV.VoidEventChannelSO playerTouchedEvent;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                playerTouchedEvent?.RaiseEvent();
            }
        }
    }
}
