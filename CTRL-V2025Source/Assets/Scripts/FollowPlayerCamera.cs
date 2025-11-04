using UnityEngine;

public class FollowPlayerCamera : MonoBehaviour
{
    /// <summary>
    ///  This script controls the MainCamera's movement linking it to a Target object (Player).
    /// This allwos the Camera to follow the Player on the Horizontal Axis.
    /// </summary>
    
    // The Target to follow (Player)
    public Transform target;
    // The speed in which the Camera follows the Player's movement
    public float smoothSpeed = 0.125f;
    // A vertical offset from the player's base.
    // This allows the Camera to be lifted from the player
    public float yOffset = 0f;
    // Offsets on the 3 axis, including Z.
    public Vector3 additionalOffset = new Vector3(0, 0, -10);

    /// <summary>
    /// A function that updates the Camera's position based on the event from the Target
    /// </summary>
    private void LateUpdate()
    {
        // Checks if a Target has been assigned
        if (target == null) return;

        // Follow only on X, keep Y fixed
        Vector3 desiredPosition = new Vector3(
            target.position.x,
            yOffset,
            0
        ) + additionalOffset;

        // Smooths the transformation to achieve a smooth animation
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}
