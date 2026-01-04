using GameSettings;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Scripts
{
    public class UIJumpWithUpToggle : MonoBehaviour
    {
        [SerializeField] private Toggle jumpToggle;

        private void Start()
        {
            // Initialize the toggle state from the global variable
            jumpToggle.isOn = KeyBindingsManager.Instance.jumpWithUp;

            // Optional: subscribe to changes from code instead of inspector
            jumpToggle.onValueChanged.AddListener(Toggle);
        }

        // Called by the Toggle's OnValueChanged event
        public void Toggle(bool value)
        {
            // Update the variable with the toggle state
            KeyBindingsManager.Instance.SetJumpWithUp(value);

            // TODO: Call your singleton/logic here to apply the setting
            Debug.Log("JumpWithUp set to: " + value);
        }
    }
}