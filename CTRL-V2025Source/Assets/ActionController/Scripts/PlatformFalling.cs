using System;

using UnityEngine;
using UnityEngine.Events;


namespace ActionController.Scripts
{
    public class PlatformFalling : MonoBehaviour
    {
        
        public UnityEvent platformFallingEvent;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                gameObject.SetActive(false);
                platformFallingEvent.Invoke();
            }
        }
    }
}
