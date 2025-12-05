using ActionController.Scripts;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Events
{
    public class PlayerResetClipboardHandler : MonoBehaviour
    {
        [SerializeField] private ClipboardSystem clipboardSystem;
        
        public void ResetClipboard()
        {
            Debug.Log("Resetting clipboard");
            clipboardSystem.Reset();
        }
    }
}