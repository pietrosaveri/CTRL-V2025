using UnityEngine;
using UnityEngine.Serialization;

namespace ActionController.Settings
{
    [CreateAssetMenu(fileName = "DetectSettings", menuName = "ActionController/DetectSettings")]
    public class DetectSettings : ScriptableObject
    {
        [Header("Copy Detection")]
        [SerializeField] public float viewDistance = 5f;
        [SerializeField] public float viewAngle = 90f;
        [SerializeField] public float detectionVerticalOffset = 0.8f;

        [SerializeField] public float horizontalPasteOffset = 1f;
        [SerializeField] public float upwardPasteOffset = 2f;
        [SerializeField] public float downwardPasteOffset = 1f;
    }
}