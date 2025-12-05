using UnityEngine;

namespace Events
{
    /// <summary>
    /// Detects when the Player enters the trigger and raises the event channel.
    /// Attach this to enemies or hazards.
    /// </summary>
    public class PlayerTouchTrigger : MonoBehaviour
    {
        [Header("Event Channel")]
        [SerializeField] private VoidEventChannelSO playerTouchedEvent;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                playerTouchedEvent?.RaiseEvent();
            }
        }
    }
}
