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

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                Debug.Log("Player colpito");
                _controller.NotifyPlayerTouched();
            }
        }
    }
}