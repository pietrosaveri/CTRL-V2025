using UnityEngine;

namespace Events_CTRLV
{
    public class BugAttachedHandler : MonoBehaviour
    {
        [SerializeField] private GameObject parasiteSprite;
        [SerializeField] private GameObject calloutBubble;
        
        public void AttachBug()
        {
            if (parasiteSprite != null)
                parasiteSprite.SetActive(true);
            if (calloutBubble != null)
                calloutBubble.SetActive(true);
        }

        public void DetachBug()
        {
            if (parasiteSprite != null)
                parasiteSprite.SetActive(false);
            if (calloutBubble != null)
                calloutBubble.SetActive(false);
        }
    }
}

