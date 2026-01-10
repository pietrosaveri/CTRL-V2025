using UnityEngine;

namespace Enemy
{
    public class Projectile : MonoBehaviour
    {
        private Vector2 _direction;
        private float _speed;

        [SerializeField] private float lifetime = 5f;
        [SerializeField] private LayerMask destroyLayer;

        [Header("Events")]
        [SerializeField] private Events_CTRLV.VoidEventChannelSO playerDeathEvent;
        [SerializeField] private Events_CTRLV.GameObjectEventChannelSO objectDestroyedEvent;

        private SpriteRenderer sr;

        public void Initialize(Vector2 direction, float speed)
        {
            _direction = direction;
            _speed = speed;
            
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            transform.position += (Vector3)(_direction * _speed * Time.deltaTime);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // Hit player
            if (collision.gameObject.CompareTag("Player"))
            {
                playerDeathEvent?.RaiseEvent();
                Destroy(gameObject);
                return;
            }

            // Destroy objects in destroyLayer
            if ((destroyLayer & (1 << collision.gameObject.layer)) != 0)
            {
                collision.gameObject.SetActive(false);
                objectDestroyedEvent?.RaiseEvent(collision.gameObject);
                Destroy(gameObject);
                return;
            }

            // Pass through turret
            if (collision.gameObject.CompareTag("Turret"))
            {
                return;
            }

            // Everything else destroys projectile
            Destroy(gameObject);
        }
    }
}