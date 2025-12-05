using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;


namespace ActionController.Scripts
{
    public class PlatformFalling : MonoBehaviour
    {
        [SerializeField] [Range(0, 10)] private float secondUntilFall = 5f;
        public UnityEvent platformFallingEvent;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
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
                gameObject.SetActive(false);
            }

            platformFallingEvent?.Invoke();
        }
    }
}
