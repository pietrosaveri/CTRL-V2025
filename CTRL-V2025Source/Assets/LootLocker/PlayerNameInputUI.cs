using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace LootLockerIntegration
{
    /// <summary>
    /// UI for first-time players to enter their display name.
    /// Shows only when the player hasn't registered a name yet.
    /// </summary>
    public class PlayerNameInputUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject nameInputPanel;
        [SerializeField] private TMP_InputField nameInputField;
        [SerializeField] private Button submitButton;
        [SerializeField] private Button skipButton;
        [SerializeField] private TextMeshProUGUI errorText;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI instructionText;

        [Header("Settings")]
        [SerializeField] private int minNameLength = 2;
        [SerializeField] private int maxNameLength = 20;
        [SerializeField] private string defaultName = "Player";

        // Events
        public event Action<string> OnNameSubmitted;
        public event Action OnNameSkipped;

        private void Awake()
        {
            if (submitButton != null)
                submitButton.onClick.AddListener(OnSubmitClicked);

            if (skipButton != null)
                skipButton.onClick.AddListener(OnSkipClicked);

            if (nameInputField != null)
            {
                nameInputField.onValueChanged.AddListener(OnNameInputChanged);
                nameInputField.characterLimit = maxNameLength;
            }
        }

        private void Start()
        {
            // Subscribe to LootLocker events
            if (LootLockerManager.Instance != null)
            {
                LootLockerManager.Instance.OnPlayerNameRequired += ShowNameInput;
                LootLockerManager.Instance.OnPlayerNameSet += OnNameSet;

                // Check if we need to show name input on start
                if (LootLockerManager.Instance.IsAuthenticated && !LootLockerManager.Instance.HasRegisteredName)
                {
                    ShowNameInput();
                }
            }

            // Hide by default
            Hide();
        }

        private void OnDestroy()
        {
            if (LootLockerManager.Instance != null)
            {
                LootLockerManager.Instance.OnPlayerNameRequired -= ShowNameInput;
                LootLockerManager.Instance.OnPlayerNameSet -= OnNameSet;
            }
        }

        /// <summary>
        /// Shows the name input UI.
        /// </summary>
        public void ShowNameInput()
        {
            if (nameInputPanel != null)
                nameInputPanel.SetActive(true);

            gameObject.SetActive(true);

            HideError();

            if (nameInputField != null)
            {
                nameInputField.text = "";
                nameInputField.Select();
                nameInputField.ActivateInputField();
            }

            // Disable player input
            DisablePlayerInput();
            
            // Pause game while entering name
            Time.timeScale = 0f;
        }

        /// <summary>
        /// Hides the name input UI.
        /// </summary>
        public void Hide()
        {
            if (nameInputPanel != null)
            
            // Re-enable player input
            EnablePlayerInput();
                nameInputPanel.SetActive(false);

            gameObject.SetActive(false);

            // Resume game
            Time.timeScale = 1f;
        }

        /// <summary>
        /// Called when the submit button is clicked.
        /// </summary>
        private void OnSubmitClicked()
        {
            string playerName = nameInputField?.text?.Trim() ?? "";

            if (!ValidateName(playerName))
                return;

            SetSubmitButtonInteractable(false);
            HideError();

            LootLockerManager.Instance.SetPlayerName(playerName, (success) =>
            {
                SetSubmitButtonInteractable(true);

                if (success)
                {
                    OnNameSubmitted?.Invoke(playerName);
                    Hide();
                }
                else
                {
                    ShowError("Failed to save name. Please try again.");
                }
            });
        }

        /// <summary>
        /// Called when the skip button is clicked.
        /// Uses a default name.
        /// </summary>
        private void OnSkipClicked()
        {
            string generatedName = $"{defaultName}_{UnityEngine.Random.Range(1000, 9999)}";

            SetSubmitButtonInteractable(false);

            LootLockerManager.Instance.SetPlayerName(generatedName, (success) =>
            {
                SetSubmitButtonInteractable(true);

                if (success)
                {
                    OnNameSkipped?.Invoke();
                    Hide();
                }
                else
                {
                    ShowError("Failed to save name. Please try again.");
                }
            });
        }

        /// <summary>
        /// Called when name input changes.
        /// </summary>
        private void OnNameInputChanged(string value)
        {
            HideError();
        }

        /// <summary>
        /// Called when the name has been successfully set.
        /// </summary>
        private void OnNameSet(string name)
        {
            Debug.Log($"[NameInputUI] Name set to: {name}");
            Hide();
        }

        /// <summary>
        /// Validates the player name.
        /// </summary>
        private bool ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                ShowError("Please enter a name");
                return false;
            }

            if (name.Length < minNameLength)
            {
                ShowError($"Name must be at least {minNameLength} characters");
                return false;
            }

            if (name.Length > maxNameLength)
            {
                ShowError($"Name cannot exceed {maxNameLength} characters");
                return false;
            }

            // Check for invalid characters (basic filter)
            foreach (char c in name)
            {
                if (!char.IsLetterOrDigit(c) && c != '_' && c != '-' && c != ' ')
                {
                    ShowError("Name can only contain letters, numbers, spaces, underscores, and hyphens");
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Shows an error message.
        /// </summary>
        private void ShowError(string message)
        {
            if (errorText != null)
            {
                errorText.text = message;
                errorText.gameObject.SetActive(true);
            }
        }

        /// <summary>
        /// Hides the error message.
        /// </summary>
        private void HideError()
        {
            if (errorText != null)
                errorText.gameObject.SetActive(false);
        }

        /// <summary>
        /// Sets the submit button interactable state.
        /// </summary>
        private void SetSubmitButtonInteractable(bool interactable)
        {
            if (submitButton != null)
                submitButton.interactable = interactable;

            if (skipButton != null)
                skipButton.interactable = interactable;
        }
        
        /// <summary>
        /// Disables player movement input while entering name.
        /// </summary>
        private void DisablePlayerInput()
        {
            // Disable PlayerController if it exists
            var playerController = FindObjectOfType<TarodevController.PlayerController>();
            if (playerController != null)
                playerController.enabled = false;
        }
        
        /// <summary>
        /// Re-enables player movement input.
        /// </summary>
        private void EnablePlayerInput()
        {
            // Re-enable PlayerController if it exists
            var playerController = FindObjectOfType<TarodevController.PlayerController>();
            if (playerController != null)
                playerController.enabled = true;
        }
    }
}
