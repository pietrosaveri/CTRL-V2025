using UnityEngine;

namespace Environment.InteractableText
{
    public class TriggerRelay : MonoBehaviour
    {
        private InteractableText owner;

        public void Init(InteractableText owner)
        {
            this.owner = owner;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (IsPlayer(other))
            {
                owner.ShowText();
            }
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (IsPlayer(other))
            {
                owner.HideText();
            }
        }

        bool IsPlayer(Collider2D other)
        {
            return ((1 << other.gameObject.layer) & owner.playerLayer) != 0;
        }
    }
}