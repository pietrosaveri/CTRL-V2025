using UnityEngine;

namespace UI.Scripts
{
    public class ClosePopupButtonCredits : MonoBehaviour
    {
        public void Close()
        {
            FindFirstObjectByType<CreditsPopupManager>()?.HidePopup();
        }
    }
}