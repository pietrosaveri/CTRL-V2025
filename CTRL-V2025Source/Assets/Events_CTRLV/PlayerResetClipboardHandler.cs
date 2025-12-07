using ActionController.Scripts;
using UnityEngine;

namespace Events_CTRLV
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