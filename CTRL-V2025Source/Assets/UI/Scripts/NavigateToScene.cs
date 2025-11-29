using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace UI.Scripts
{
    public class NavigateToScene : MonoBehaviour
    {
        [SerializeField] private Object sceneAsset;   // Drag a Scene asset here in the Inspector
        private string sceneName;

        private void Awake()
        {
#if UNITY_EDITOR
            if (sceneAsset != null)
            {
                // Convert from SceneAsset to string name
                string path = AssetDatabase.GetAssetPath(sceneAsset);
                sceneName = System.IO.Path.GetFileNameWithoutExtension(path);
            }
#else
            // In builds the sceneAsset reference is stripped, so we need a manual fallback
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError($"{nameof(NavigateToScene)}: Scene reference missing!");
            }
#endif
        }

        /// <summary>
        /// Call this from a UI Button's OnClick event.
        /// </summary>
        public void LoadScene()
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError("NavigateToScene: Scene name not set or invalid.");
                return;
            }

            SceneManager.LoadScene(sceneName);
        }
    }
}