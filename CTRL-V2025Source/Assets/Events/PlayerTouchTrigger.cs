using UnityEngine;
using UnityEngine.Events;

namespace Events
{
    [DisallowMultipleComponent]
    public class PlayerTouchTrigger : MonoBehaviour
    {
        [Header("Events")]
        [SerializeField] private UnityEvent onPlayerTouched;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                onPlayerTouched?.Invoke();
            }
        }
    }
}