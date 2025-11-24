using UnityEngine;
using Events;
using ActionController.Scripts;

namespace Firewall
{
    [RequireComponent(typeof(ClipboardCapabilities))]
    public class Firewall : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float speed = 2f;
        [SerializeField] private Vector2 moveDirection = Vector2.right;

        private void Update()
        {
            // Move the firewall
            transform.Translate(moveDirection * speed * Time.deltaTime);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // Check for player collision
            if (collision.gameObject.CompareTag("Player"))
            {
                // Trigger player death using the same approach as Projectile.cs
                collision.gameObject.GetComponent<PlayerDeathHandler>()?.TriggerDeath();
            }
        }
    }
}
