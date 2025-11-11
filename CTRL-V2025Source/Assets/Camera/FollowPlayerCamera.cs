using UnityEngine;

public class FollowPlayerCamera : MonoBehaviour
{
    /// <summary>
    /// Smoothly follows the player horizontally, and vertically only when the player
    /// moves beyond vertical thresholds. The top and bottom thresholds are independent.
    /// </summary>

    [Header("Target")]
    public Transform target;

    [Header("Camera Follow Settings")]
    [Tooltip("How smoothly the camera follows movement (0 = instant, 1 = slow)")]
    [Range(0f, 1f)]
    public float smoothSpeed = 0.125f;

    [Tooltip("Vertical offset for the base camera height")]
    public float baseYOffset = 0f;

    [Tooltip("Upward distance before the camera starts following")]
    public float topThreshold = 2f;

    [Tooltip("Downward distance before the camera starts following")]
    public float bottomThreshold = 1f;

    [Tooltip("Offsets on the 3 axes, including Z depth")]
    public Vector3 additionalOffset = new Vector3(0, 0, -10);

    private float targetY; // camera's intended Y position

    private void Start()
    {
        targetY = transform.position.y;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Always follow X
        float targetX = target.position.x;

        // Player's Y relative to camera
        float playerY = target.position.y + baseYOffset;
        float cameraY = targetY;

        // Separate thresholds for upward and downward movement
        if (playerY > cameraY + topThreshold)
        {
            // Move camera up but leave a small headroom
            targetY = playerY - topThreshold;
        }
        else if (playerY < cameraY - bottomThreshold)
        {
            // Move camera down but leave a small floor margin
            targetY = playerY + bottomThreshold;
        }

        // Smooth vertical follow
        float smoothedY = Mathf.Lerp(transform.position.y, targetY, smoothSpeed);

        // Combine final camera position
        Vector3 desiredPosition = new Vector3(targetX, smoothedY, 0) + additionalOffset;
        transform.position = desiredPosition;
    }
}