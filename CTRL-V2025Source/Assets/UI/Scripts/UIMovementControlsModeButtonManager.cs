using GameSettings;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace UI.Scripts
{
    public class UIMovementControlsModeButtonManager : MonoBehaviour
    {
        [SerializeField]
        private KeyBindingsManager.MovementPresets preset;

        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        private void Update()
        {
            var current = KeyBindingsManager.Instance.currentMovementPreset;
            bool isActive = current == preset;

            if (isActive)
            {
                // Forces "selected / pressed-like" visual state
                if (EventSystem.current.currentSelectedGameObject != gameObject)
                    EventSystem.current.SetSelectedGameObject(gameObject);
            }
            else
            {
                if (EventSystem.current.currentSelectedGameObject == gameObject)
                    EventSystem.current.SetSelectedGameObject(null);
            }
        }
    }
}