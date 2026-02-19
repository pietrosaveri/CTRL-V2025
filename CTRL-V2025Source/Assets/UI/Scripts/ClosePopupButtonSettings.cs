using UnityEngine;

namespace UI.Scripts
{
    public class ClosePopupButtonSettings : MonoBehaviour
    {
        public void Close()
        {
            FindFirstObjectByType<SettingsScenePopupManager>()?.HidePopup();
        }
    }
}