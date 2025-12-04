using System;
using GameSettings;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Scripts
{
    public class KeyBindingUIManager : MonoBehaviour
    {
        public GameObject keyBindingRowPrefab; // prefab with Text + Button
        public Transform container;            // parent for all rows

        private void Start()
        {
            PopulateUI();
        }

        private void PopulateUI()
        {
            // Loop through all actions in the enum
            foreach (PlayerAction action in Enum.GetValues(typeof(PlayerAction)))
            {
                GameObject row = Instantiate(keyBindingRowPrefab, container);
            
                TMP_Text actionText = row.transform.Find("ActionText").GetComponent<TMP_Text>();
                Button keyButton = row.transform.Find("KeyButton").GetComponent<Button>();
                TMP_Text keyButtonText = keyButton.GetComponentInChildren<TMP_Text>();

                actionText.text = action.ToString();
                keyButtonText.text = KeyBindingsManager.Instance.GetKey(action).ToString();

                // Add listener to start key rebinding
                keyButton.onClick.AddListener(() => StartCoroutine(WaitForKey(action, keyButtonText)));
            }
            
            LayoutRebuilder.ForceRebuildLayoutImmediate(container.GetComponent<RectTransform>());
        }

        private System.Collections.IEnumerator WaitForKey(PlayerAction action, TMP_Text keyText)
        {
            keyText.text = "Press any key...";
            bool keyPressed = false;

            while (!keyPressed)
            {
                foreach (KeyCode kcode in Enum.GetValues(typeof(KeyCode)))
                {
                    if (Input.GetKeyDown(kcode))
                    {
                        if (kcode == KeyCode.Escape)
                        {
                            // Cancel the rebinding, restore previous key text
                            keyText.text = KeyBindingsManager.Instance.GetKey(action).ToString();
                            keyPressed = true; // exit coroutine
                            break;
                        }

                        // Assign the new key
                        KeyBindingsManager.Instance.SetKey(action, kcode);
                        keyText.text = kcode.ToString();
                        keyPressed = true;
                        break;
                    }
                }
                yield return null;
            }
        }
    }
}