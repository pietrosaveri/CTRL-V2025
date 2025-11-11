using System;
using UnityEngine;


namespace ActionController.Scripts
{
    public class PlatformFalling : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                gameObject.SetActive(false);
            }
        }
    }
}
