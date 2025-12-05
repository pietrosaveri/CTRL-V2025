using Events;
using UnityEngine;

namespace Environment.Firewall
{
    public class Firewall : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float speed = 2f;
        [SerializeField] private Vector2 moveDirection = Vector2.right;

        private void Update()
        {
            // Move the firewall
            transform.Translate(moveDirection * speed * Time.deltaTime);
        }
    }
}
