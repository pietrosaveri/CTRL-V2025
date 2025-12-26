using GameSettings;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Scripts
{
    public class UISwitchCtrlShiftToggle : MonoBehaviour
    {
        [SerializeField] private Toggle toggle;

        private void Start()
        {
            // Initialize the toggle state from the global variable
            toggle.isOn = KeyBindingsManager.Instance.isShiftSetAsMeta;

            // Optional: subscribe to changes from code instead of inspector
            toggle.onValueChanged.AddListener(Toggle);
        }

        // Called by the Toggle's OnValueChanged event
        public void Toggle(bool value)
        {
            // Update the variable with the toggle state
            if (value)
            {
                // Set Shift
                KeyBindingsManager.Instance.SetShiftAsMetaButton();
            }
            else
            {
                // Set Ctrl / Cmd
                KeyBindingsManager.Instance.SetCtrlCmdAsMetaButton();
            }

            // TODO: Call your singleton/logic here to apply the setting
            Debug.Log("Meta button set to: " + KeyBindingsManager.Instance.GetKey(PlayerAction.Ctrl) + 
                      " and " + KeyBindingsManager.Instance.GetKey(PlayerAction.CtrlAlternative));
        }
    }
}