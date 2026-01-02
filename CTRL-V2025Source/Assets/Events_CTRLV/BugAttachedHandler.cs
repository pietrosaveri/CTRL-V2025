using UnityEngine;

namespace Events_CTRLV
{
    public class BugAttachedHandler : MonoBehaviour
    {
        [SerializeField] private GameObject parasiteSprite;
        
        public void AttachBug()
        {
            if (parasiteSprite != null)
                parasiteSprite.SetActive(true);
        }

        public void DetachBug()
        {
            if (parasiteSprite != null)
                parasiteSprite.SetActive(false);
        }
    }
}

