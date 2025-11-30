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
        public int copyCost = 10;

        [Tooltip("RAM added when using the Paste action (0–100).")]
        [Range(0f, 100f)]
        public int pasteCost = 20;

        [Tooltip("RAM added when using the Cut action (0–100).")]
        [Range(0f, 100f)]
        public int cutCost = 30;

        [Tooltip("RAM added when using the Undo action (0–100).")]
        [Range(0f, 100f)]
        public int undoCost = 40;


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