using Enemy;
using UnityEngine;

namespace Environment.ClipboardResetWall
{
    [RequireComponent(typeof(WallController))]
    public class ResetWallTouchPlayer : MonoBehaviour
    {
        private WallController _controller;

        private void Awake()
        {
            _controller = GetComponent<WallController>();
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