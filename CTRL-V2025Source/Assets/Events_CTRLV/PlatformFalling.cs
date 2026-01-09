using System.Collections;
using UnityEngine;

namespace Events_CTRLV
{
    public class PlatformFalling : MonoBehaviour
    {
        [SerializeField] [Range(0, 10)] private float secondUntilFall = 5f;
        [SerializeField] private Events_CTRLV.GameObjectEventChannelSO platformFallingEvent;
        [SerializeField] private Animator animator;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {   
                SetTriggerSafe("Activated");
                StartCoroutine(PlatformFall(secondUntilFall));
            }
        }
        
        IEnumerator PlatformFall(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            print("PlatformNotYetFalling");
            
            if (gameObject.activeInHierarchy)
            {
                Debug.Log("PlatformFalls");
                SetTriggerSafe("Idle");
                gameObject.SetActive(false);
            }

            platformFallingEvent?.RaiseEvent(gameObject);
        }

        private void SetTriggerSafe(string trigger)
        {
            if (animator != null)
            {
                animator.ResetTrigger("Activated");
                animator.ResetTrigger("Idle");
                
                animator.SetTrigger(trigger);
                
                animator.SetFloat("Speed", 1f/secondUntilFall);
            }
        }
    }
}
