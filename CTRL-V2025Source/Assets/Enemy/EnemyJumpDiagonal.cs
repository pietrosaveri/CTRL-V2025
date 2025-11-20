using UnityEngine;

namespace Enemy
{
    [RequireComponent(typeof(EnemyController))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyJumpDiagonal : MonoBehaviour
    {
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;
        [SerializeField] private float jumpForce = 5f;
        [SerializeField] private float horizontalForce = 2f;
        [SerializeField] private float jumpCooldown = 1.5f;

        private Rigidbody2D _rb;
        private EnemyController _controller;
        private float _nextJumpTime = 0f;
        private int _direction = 1; // 1 = to B, -1 = to A

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _controller = GetComponent<EnemyController>();

            _rb.gravityScale = 2f;
            _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            _direction = 1;
        }

        private void Update()
        {
            // Check direction on x axis. If enemy goes over a point, it changes direction
            if ((_direction == 1 && transform.position.x >= pointB.position.x) ||
                (_direction == -1 && transform.position.x <= pointA.position.x))
            {
                _direction *= -1;
                Flip();
            }

            // Periodic diagonal jump
            if (Time.time >= _nextJumpTime)
            {
                Vector2 jumpVector = new Vector2(_direction * horizontalForce, jumpForce);
                _rb.AddForce(jumpVector, ForceMode2D.Impulse);

                _nextJumpTime = Time.time + jumpCooldown;
            }
        }

        // Change direction
        private void Flip()
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * _direction;
            transform.localScale = scale;
        }
    }
}