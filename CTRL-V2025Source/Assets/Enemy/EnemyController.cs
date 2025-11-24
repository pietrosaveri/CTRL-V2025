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

        public float Speed => speed;
        public string EnemyName => enemyName;
        
        [Header("Events")]
        [SerializeField] private UnityEvent onPlayerTouched;

        // Notify player touched
        public void NotifyPlayerTouched()
        {
            onPlayerTouched?.Invoke();
        }
    }
}