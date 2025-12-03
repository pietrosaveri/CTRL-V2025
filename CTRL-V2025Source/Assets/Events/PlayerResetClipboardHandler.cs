using ActionController.Scripts;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Events
{
    public class PlayerResetClipboardHandler : MonoBehaviour
    {
        [Header("Events")]
        [SerializeField] private UnityEvent onTouch;
        
        [SerializeField] private ClipboardSystem clipboardSystem;
        
        public void TriggerEvent()
        {
            Debug.Log("Clipboard reset");
            onTouch?.Invoke();
        }
        
        public void ResetClipboard()
        {
            Debug.Log("Resetting clipboard");
            clipboardSystem.Reset();
        }
    }
}