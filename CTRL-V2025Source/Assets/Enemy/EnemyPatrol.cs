using UnityEngine;

namespace Enemy
{
    [RequireComponent(typeof(EnemyController))]
    public class EnemyPatrol : MonoBehaviour
    {
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;

        private Vector3 _target;
        private EnemyController _controller;

        private void Awake()
        {
            _controller = GetComponent<EnemyController>();
            _target = pointB.position;
        }

        private void Update()
        {
            transform.position = Vector3.MoveTowards(transform.position, _target, _controller.Speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, _target) < 0.1f)
            {
                _target = _target == pointA.position ? pointB.position : pointA.position;
                Flip();
            }
        }

        private void Flip()
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
}