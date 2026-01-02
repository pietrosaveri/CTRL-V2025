using UnityEngine;
using UnityEngine.Events;

namespace UI.Scripts
{
    public class UIListenToKeyPressBtn : MonoBehaviour
    {
        [Header("Key to listen for")]
        public KeyCode key;

        [Header("Function to call on key press")]
        public UnityEvent onKeyPressed;

        private void Update()
        {
            if (Input.GetKeyDown(key))
            {
                onKeyPressed?.Invoke();
            }
        }
    }
}