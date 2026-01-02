using UnityEngine;
using UnityEngine.Events;

namespace Enemy
{
    [DisallowMultipleComponent]
    public class EnemyController : MonoBehaviour
    {
        [Header("Enemy Settings")]
        [SerializeField] private float speed = 2f;
        [SerializeField] private float aggroRange = 5f;

        private Transform player;

        public float Speed => speed;
        
        [SerializeField] private MovementBehavior movement;

        [Header("Animation")]
        [SerializeField] private Animator animator;

        private void Awake()
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
        }
        
        private void Update()
        {
            if (player != null && Vector2.Distance(transform.position, player.position) <= aggroRange)
            {
                movement.MoveTowards(player.position);
                SetTriggerSafe("Follow"); // Trigger follow animation
            }
            else
            {
                movement.Patrol();
                SetTriggerSafe("Patrol"); // Trigger patrol animation
            }
        }

        private void SetTriggerSafe(string triggerName)
        {
            if (animator == null)
                return;

            // reset all triggers to avoid conflicts
            animator.ResetTrigger("Follow");
            animator.ResetTrigger("Patrol");

            animator.SetTrigger(triggerName);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, aggroRange);
        }
    }
}