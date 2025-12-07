using UnityEngine;
using TMPro;

namespace Capacitor
{
    /// <summary>
    /// Displays countdown timer above the capacitor
    /// Shows seconds and milliseconds (e.g., "3.45")
    /// </summary>
    [RequireComponent(typeof(TextMeshPro))]
    public class CapacitorTimer : MonoBehaviour
    {
        private TextMeshPro _text;
        private Environment.Capacitor.Capacitor _capacitor;
        
        private Color _activeColor = Color.red;
        private Color _inactiveColor = Color.gray;
        private float _offsetY = 0.8f;
        
        /// <summary>
        /// Set timer colors from parent Capacitor
        /// </summary>
        public void SetColors(Color active, Color inactive)
        {
            _activeColor = active;
            _inactiveColor = inactive;
        }
        
        /// <summary>
        /// Set timer offset from parent Capacitor
        /// </summary>
        public void SetOffset(float offset)
        {
            _offsetY = offset;
            if (transform != null)
            {
                transform.localPosition = new Vector3(0, _offsetY, 0);
            }
        }
        
        private void Awake()
        {
            _text = GetComponent<TextMeshPro>();
            _capacitor = GetComponentInParent<Environment.Capacitor.Capacitor>();
            
            // Setup text appearance
            _text.alignment = TextAlignmentOptions.Center;
            _text.color = _inactiveColor;
            
            // Position above capacitor
            transform.localPosition = new Vector3(0, _offsetY, 0);
        }
        
        private void Update()
        {
            if (_capacitor == null) return;
            
            float remainingTime = _capacitor.GetRemainingTime();
            bool isActive = _capacitor.IsActive();
            
            // Show timer only if capacitor is active or frozen
            if (isActive || remainingTime < _capacitor.GetCountdownTime())
            {
                // Format: seconds.milliseconds (e.g., "3.45")
                _text.text = remainingTime.ToString("F2") + "s";
                _text.color = isActive ? _activeColor : _inactiveColor;
                _text.enabled = true;
            }
            else
            {
                // Hide timer when inactive and fresh
                _text.enabled = false;
            }
        }
    }
}
