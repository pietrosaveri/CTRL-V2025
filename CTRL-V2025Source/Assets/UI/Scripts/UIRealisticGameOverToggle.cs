using GameSettings;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Scripts
{
    public class UIRealisticGameOverToggle : MonoBehaviour
    {
        [SerializeField] private Toggle toggle;

        private void Start()
        {
            // Initialize the toggle state from the global variable
            toggle.isOn = KeyBindingsManager.Instance.useRealisticGameOverScreen;

            // Optional: subscribe to changes from code instead of inspector
            toggle.onValueChanged.AddListener(Toggle);
        }

        // Called by the Toggle's OnValueChanged event
        public void Toggle(bool value)
        {
            // Update the variable with the toggle state
            KeyBindingsManager.Instance.useRealisticGameOverScreen = value;

            // TODO: Call your singleton/logic here to apply the setting
            Debug.Log("Game Over Screen set to: " + (value ? "BSOD" : "Standard"));
        }
    }
}