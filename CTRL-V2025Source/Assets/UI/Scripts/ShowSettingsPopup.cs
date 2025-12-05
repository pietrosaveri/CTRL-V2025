using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI.Scripts
{
    public class SettingsScenePopupManager : MonoBehaviour
    {
        [Header("Name of the popup scene")]
        public string popupSceneName;

        [Header("Optional: Fullscreen blocker to prevent clicks behind popup")]
        public GameObject inputBlockerPrefab;

        private bool isPopupLoaded = false;
        private GameObject inputBlockerInstance;

        /// <summary>
        /// Call this from a Button to toggle the popup
        /// </summary>
        public void TogglePopup()
        {
            print("Button clicked");
            if (!isPopupLoaded)
                ShowPopup();
            else
                HidePopup();
        }

        /// <summary>
        /// Load the popup additively
        /// </summary>
        public void ShowPopup()
        {
            if (isPopupLoaded) return;

            // Create input blocker if assigned
            if (inputBlockerPrefab != null && inputBlockerInstance == null)
            {
                inputBlockerInstance = Instantiate(inputBlockerPrefab, Vector3.zero, Quaternion.identity);
                // Make sure it's on top
                Canvas canvas = inputBlockerInstance.GetComponent<Canvas>();
                if (canvas != null)
                {
                    canvas.overrideSorting = true;
                    canvas.sortingOrder = 100;
                }
            }
            
            // Load the popup scene additively
            SceneManager.LoadSceneAsync(popupSceneName, LoadSceneMode.Additive).completed += (op) =>
            {
                FindFirstObjectByType<PauseManager>()?.DisableEscExit();
                
                
                Scene popupScene = SceneManager.GetSceneByName(popupSceneName);
                if (!popupScene.IsValid())
                {
                    Debug.LogError("Failed to load popup scene: " + popupSceneName);
                    return;
                }

                foreach (GameObject obj in popupScene.GetRootGameObjects())
                {
                    Canvas canvas = obj.GetComponent<Canvas>();
                    if (canvas != null)
                    {
                        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                        canvas.overrideSorting = true;
                        canvas.sortingOrder = 101;
                    }
                }

                isPopupLoaded = true;
            };
        }

        /// <summary>
        /// Unload the popup scene
        /// </summary>
        public void HidePopup()
        {
            if (!isPopupLoaded) return;

            // Destroy the input blocker if exists
            if (inputBlockerInstance != null)
                Destroy(inputBlockerInstance);

            SceneManager.UnloadSceneAsync(popupSceneName).completed += (op) =>
            {
                isPopupLoaded = false;
            };
            
            FindFirstObjectByType<PauseManager>()?.EnableEscExit();
        }
    }
}
