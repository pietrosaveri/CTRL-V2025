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
                // Qui puoi chiamare il trigger di morte
                collision.gameObject.GetComponent<PlayerDeathHandler>()?.TriggerDeath();
                Destroy(gameObject);
            }

            if ((destroyLayer & (1 << collision.gameObject.layer)) != 0)
            {
                Destroy(collision.gameObject); // distrugge blocchi Copyable
                Destroy(gameObject);
            }

            // Altri layer → distruggi proiettile
            Destroy(gameObject);
        }
    }
}