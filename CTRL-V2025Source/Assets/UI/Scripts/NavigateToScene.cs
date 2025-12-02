using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace UI.Scripts
{
    public class NavigateToScene : MonoBehaviour
    {
        [SerializeField] private Object sceneAsset;
        [SerializeField, HideInInspector] private string sceneName;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (sceneAsset != null)
            {
                string path = AssetDatabase.GetAssetPath(sceneAsset);
                sceneName = System.IO.Path.GetFileNameWithoutExtension(path);
                EditorUtility.SetDirty(this);
            }
        }
#endif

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