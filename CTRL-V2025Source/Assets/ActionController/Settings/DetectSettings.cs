using UnityEngine;

namespace ActionController.Settings
{
    [CreateAssetMenu(fileName = "DetectSettings", menuName = "ActionController/DetectSettings")]
    public class DetectSettings : ScriptableObject
    {
        [Header("Copy Detection")]
        public float viewDistance = 5f;
        public float viewAngle = 45f;
        // Mask used in DetectUtils (overlapCircle)
        public LayerMask copyableMask;

        [Header("Paste Settings")]
        public float pasteOffset = 2f;
    }
}