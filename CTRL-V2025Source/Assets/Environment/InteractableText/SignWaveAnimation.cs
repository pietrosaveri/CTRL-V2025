using UnityEngine;

public class SignWaveAnimation : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.5f;      // How far up/down
    [SerializeField] private float frequency = 0.1f;      // Wave tightness
    [SerializeField] private float speed = 2f;            // Animation speed
    
    private float startY;
    
    void Start()
    {
        // Store the original Y position
        startY = transform.position.y;
    }
    
    void Update()
    {
        // Calculate new Y position based on X position and time
        float newY = startY + Mathf.Sin((transform.position.x * frequency) + (Time.time * speed)) * amplitude;
        
        // Apply the new position
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
