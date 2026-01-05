using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI.Scripts
{
    public class InfoPopupCloseButton : MonoBehaviour
    {
        public void ClosePopup()
        {
            Scene currentScene = gameObject.scene;
            SceneManager.UnloadSceneAsync(currentScene);
        }
    }
}