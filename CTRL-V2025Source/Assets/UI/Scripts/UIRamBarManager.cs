using ActionController.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Scripts
{
    public class UIRamBarManager : MonoBehaviour
    {
        // The ScriptableObject defining the colors
        [SerializeField] private UIRamBarSettings settings;
    
        // The RamSystem component that handles the RAM feature
        [SerializeField] private RamSystem ramSystem;
    
        // The Image that represents the RAM bar, which represents the GUI to update
        [SerializeField] private Image ramBar;

        private float _targetCapacity;
        private float _currentCapacity;
        private bool _isCritical;

        private void Start()
        {
            if (ramBar != null)
                ramBar.fillAmount = ramSystem.RamCapacity / 100f;
        }


        // Update is called once per frame
        void Update()
        {
            // Read values
            _isCritical = ramSystem.IsCritical;
            _currentCapacity = ramBar.fillAmount;
            _targetCapacity = ramSystem.RamCapacity / 100f;

            // Determine speed depending on increase or decrease
            var speed = (_targetCapacity > ramBar.fillAmount)
                ? settings.incrementSpeed
                : settings.decrementSpeed;

            // Smoothly interpolate current fill towards target
            ramBar.fillAmount = Mathf.Lerp(ramBar.fillAmount, _targetCapacity, Time.deltaTime * speed);
        
            // Calculate appropriate GUI color
            var color = GetBarColor();
        
            // Update the Image's color
            //ramBar.color = color;
            ramBar.color = Color.Lerp(ramBar.color, color, Time.deltaTime * speed);
        }
    
        // Calculates the appropriate color for the GUI
        private Color GetBarColor()
        {
            var visualPercent = _currentCapacity * 100f;
        
            if (_isCritical)
                return settings.criticalBarColor;
            else if (visualPercent <= 25f)
                return settings.lowBarColor;
            else if (visualPercent <= 50f)
                return settings.midLowBarColor;
            else if (visualPercent <= 75f)
                return settings.midHighBarColor;
            else
                return settings.highBarColor;
        }
    }
}
