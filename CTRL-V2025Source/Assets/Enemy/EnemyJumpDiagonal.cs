using UnityEngine;

namespace Enemy
{
    [RequireComponent(typeof(Rigidbody2D), typeof(EnemyController))]
    public class EnemyJumpDiagonalMovement : MovementBehavior
    {
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;
        [SerializeField] private float jumpForce = 5f;
        [SerializeField] private float horizontalForce = 2f;
        [SerializeField] private float jumpCooldown = 1.5f;

        private Rigidbody2D rb;
        private float nextJumpTime;
        private Transform targetPoint;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 2f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            targetPoint = pointB;
        }

        public override void Patrol()
        {
            if ((targetPoint == pointB && transform.position.x >= pointB.position.x) ||
                (targetPoint == pointA && transform.position.x <= pointA.position.x))
            {
                targetPoint = targetPoint == pointA ? pointB : pointA;
            }

            TryJump(targetPoint.position);
        }

        public override void MoveTowards(Vector2 targetPosition)
        {
            TryJump(targetPosition);
        }

        private void TryJump(Vector2 destination)
        {
            if (Time.time < nextJumpTime) return;

            Vector2 jumpDir = ((Vector2)destination - (Vector2)transform.position).normalized;
            Vector2 jumpVector = new Vector2(jumpDir.x * horizontalForce, jumpForce);

            // Flip
            float dir = jumpVector.x;
            FlipTowards(dir);

            rb.AddForce(jumpVector, ForceMode2D.Impulse);
            nextJumpTime = Time.time + jumpCooldown;
        }

        private void FlipTowards(float direction)
        {
            if (direction == 0) return;

            Vector3 scale = transform.localScale;
            float currentSign = Mathf.Sign(scale.x);

            if (currentSign != Mathf.Sign(direction))
                scale.x *= -1;

            transform.localScale = scale;
        }
    }
}
