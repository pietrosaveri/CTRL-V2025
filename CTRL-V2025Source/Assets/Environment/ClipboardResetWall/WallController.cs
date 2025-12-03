using Enemy;
using UnityEngine;
using UnityEngine.Events;

namespace Environment.ClipboardResetWall
{
    [DisallowMultipleComponent]
    public class WallController : MonoBehaviour
    {
        [Header("Events")]
        [SerializeField] private UnityEvent onPlayerTouched;

        public void NotifyPlayerTouched()
        {
            onPlayerTouched?.Invoke();
        }
    }
}