using UnityEngine;

namespace ActionController.Scripts
{
    /// <summary>
    /// Attach to any object to control whether it can be copied and/or cut.
    /// This avoids relying on tags and lets you combine capabilities.
    /// </summary>
    public class ClipboardCapabilities : MonoBehaviour
    {
        [Tooltip("If true, this object can be targeted by CTRL-C copy.")]
        public bool canCopy = true;

        [Tooltip("If true, this object can be targeted by CTRL-X cut.")]
        public bool canCut = true;
        
        [Tooltip("If true, this object can be targeted by CTRL-Z undone.")] 
        public bool canUndo = true;
    }
}
