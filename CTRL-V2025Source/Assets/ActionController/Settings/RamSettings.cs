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
        [Tooltip("RAM drained automatically over time (0–100). Interpreted as amount lost per 'timeUnit'.")]
        [Range(0f, 100f)]
        public float autoDecrease = 10f;

        [Tooltip("The amount of real-world seconds before each auto-decrease tick (e.g. 0.2 = 5 times/second).")]
        [Min(0.01f)]
        public float timeUnit = 0.2f;
    }
}