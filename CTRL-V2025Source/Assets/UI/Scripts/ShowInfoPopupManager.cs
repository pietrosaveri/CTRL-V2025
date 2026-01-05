using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI.Scripts
{
    public class ShowInfoPopupManager : MonoBehaviour
    {
        [SerializeField]
        private string infoPopupSceneName = "WebInfoPopup";

        private bool popupShown = false;

        private void Start()
        {
#if UNITY_WEBGL
            ShowPopup();
#endif
        }

        private void ShowPopup()
        {
            if (popupShown)
                return;

            popupShown = true;
            SceneManager.LoadSceneAsync(infoPopupSceneName, LoadSceneMode.Additive);
        }
    }
}