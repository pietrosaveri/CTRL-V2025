using UnityEngine;

namespace Enemy
{
    [RequireComponent(typeof(EnemyController))]
    public class EnemyFlyingMovement : MovementBehavior
    {
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;
        [SerializeField] private float speed = 2f;

        private Vector3 target;

        private void Awake()
        {
            target = pointB.position;
            
            if (TryGetComponent<Rigidbody2D>(out var rb))
            {
                rb.gravityScale = 0;
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            }
        }

        public override void Patrol()
        {
            Move(target);
            if (Vector3.Distance(transform.position, target) < 0.1f)
                target = target == pointA.position ? pointB.position : pointA.position;
        }

        public override void MoveTowards(Vector2 targetPosition)
        {
            Move(targetPosition);
        }

        private void Move(Vector2 destination)
        {
            float dir = destination.x - transform.position.x;
            FlipTowards(dir);

            transform.position = Vector3.MoveTowards(
                transform.position,
                destination,
                speed * Time.deltaTime
            );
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