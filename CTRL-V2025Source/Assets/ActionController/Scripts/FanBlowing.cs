using System;
using UnityEngine;

namespace ActionController.Scripts
{ 
    public class FanBlowing : MonoBehaviour
    {
        [SerializeField] private float fanStrength = 200f;

        private void Awake()
        {
        }
        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                Rigidbody2D playerRb = other.gameObject.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    Vector2 pushDirection = transform.up;
                    playerRb.AddForce(pushDirection * fanStrength);
                }
            }
        }
    }
}
