using UnityEngine;
using UnityEngine.Events;

namespace Enemy
{
    [DisallowMultipleComponent]
    public class EnemyController : MonoBehaviour
    {
        [Header("Enemy Settings")]
        [SerializeField] private string enemyName;
        [SerializeField] private float speed = 2f;
        [SerializeField] private float aggroRange = 5f;

        [Header("Events")]
        [SerializeField] private UnityEvent onPlayerTouched;

        private Transform player;

        public float Speed => speed;
        public string EnemyName => enemyName;
        
        [SerializeField] private MovementBehavior movement;

        private void Awake()
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
        }
        
        private void Update()
        {
            if (player != null && Vector2.Distance(transform.position, player.position) <= aggroRange)
            {
                movement.MoveTowards(player.position);
            }
            else
            {
                movement.Patrol();
            }
        }

        public void NotifyPlayerTouched()
        {
            onPlayerTouched?.Invoke();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, aggroRange);
        }
    }
}