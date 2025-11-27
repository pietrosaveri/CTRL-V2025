using Events;
using UnityEngine;

namespace Enemy
{
    public class Projectile : MonoBehaviour
    {
        private Vector2 _direction;
        private float _speed;

        [SerializeField] private float lifetime = 5f;
        [SerializeField] private LayerMask destroyLayer;

        public void Initialize(Vector2 direction, float speed)
        {
            _direction = direction;
            _speed = speed;
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            transform.position += (Vector3)(_direction * _speed * Time.deltaTime);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                // Trigger player dies
                collision.gameObject.GetComponent<PlayerDeathHandler>()?.TriggerDeath();
                Destroy(gameObject);
            }

            // Destroy objects in destroyLayer
            if ((destroyLayer & (1 << collision.gameObject.layer)) != 0)
            {
                Destroy(collision.gameObject); 
                Destroy(gameObject);
            }
            
            // Pass through turret
            if (collision.gameObject.CompareTag("Turret"))
            {
                return;
            }

            // Other layers -> destroy objects
            Destroy(gameObject);
        }
    }
}