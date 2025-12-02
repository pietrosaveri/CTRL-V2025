using UnityEngine;

namespace Enemy
{
    [RequireComponent(typeof(EnemyController))]
    public class EnemyPatrolMovement : MovementBehavior
    {
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;
        [SerializeField] private float speed = 2f;

        private Vector3 target;

        private void Awake()
        {
            target = pointB.position;
        }

        public override void Patrol()
        {
            Move(target);

            if (Mathf.Abs(transform.position.x - target.x) < 0.1f)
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
                new Vector2(destination.x, transform.position.y),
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