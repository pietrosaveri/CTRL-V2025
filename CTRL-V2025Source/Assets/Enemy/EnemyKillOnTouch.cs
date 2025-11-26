using UnityEngine;

namespace Enemy
{
    [RequireComponent(typeof(EnemyController))]
    public class EnemyKillOnTouch : MonoBehaviour
    {
        private EnemyController _controller;

        private void Awake()
        {
            _controller = GetComponent<EnemyController>();
        }

        // If hit with player -> call controller that notifies player touched
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                _controller.NotifyPlayerTouched();
            }
        }
    }
}