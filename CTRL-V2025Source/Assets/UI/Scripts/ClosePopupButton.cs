using UnityEngine;

namespace UI.Scripts
{
    public class ClosePopupButton : MonoBehaviour
    {
        public void Close()
        {
            FindFirstObjectByType<SettingsScenePopupManager>()?.HidePopup();
        }
    }
}