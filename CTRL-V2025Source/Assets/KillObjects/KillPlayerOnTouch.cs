using UnityEngine;
using Events;

namespace KillObjects
{
    /// <summary>
    /// Simple script to kill the player on contact.
    /// Works with both Colliders (Collision) and Triggers.
    /// </summary>
    public class KillPlayerOnTouch : MonoBehaviour
    {
        // Handle physical collisions
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                collision.gameObject.GetComponent<PlayerDeathHandler>()?.TriggerDeath();
            }
        }

        // Handle trigger overlaps
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                other.GetComponent<PlayerDeathHandler>()?.TriggerDeath();
            }
        }
    }
}
