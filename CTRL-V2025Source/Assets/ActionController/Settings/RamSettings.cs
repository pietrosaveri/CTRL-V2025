using UnityEngine;

namespace ActionController.Settings
{
    [CreateAssetMenu(
        fileName = "RamSettings",
        menuName = "ActionController/RamSettings",
        order = 0
    )]
    public class RamSettings : ScriptableObject
    {
        [Header("Action RAM Costs")]
        [Tooltip("RAM added when using the Copy action (0–100).")]
        [Range(0f, 100f)]
        public float copyCost = 10f;

        [Tooltip("RAM added when using the Paste action (0–100).")]
        [Range(0f, 100f)]
        public float pasteCost = 20f;

        [Tooltip("RAM added when using the Cut action (0–100).")]
        [Range(0f, 100f)]
        public float cutCost = 30f;

        [Tooltip("RAM added when using the Undo action (0–100).")]
        [Range(0f, 100f)]
        public float undoCost = 40f;


        [Header("Automatic Decrease")]
        [Tooltip("RAM drained automatically over 1 second of time.")]
        [Range(0f, 100f)]
        public float decreasePerSecond = 10f;
        
        [Header("Initial State")]
        [Tooltip("How much RAM is filled at the beginning")]
        [Range(0f, 100f)]
        public float initialRam = 0f;
        
        [Header("Critical State")]
        [Tooltip("How much RAM needs to be filled to trigger the CRITICAL STATE")]
        [Range(0f, 100f)]
        public float criticalThreshold = 90f;
    }
}