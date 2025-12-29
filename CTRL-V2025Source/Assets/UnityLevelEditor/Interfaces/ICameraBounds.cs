using UnityEngine;

namespace UnityLevelEditor.Interfaces
{
    /// <summary>
    /// Interface for camera controllers that support bounds/confiner settings.
    /// Implement this on your camera controller to allow the level builder to configure bounds.
    /// 
    /// This provides a clean abstraction layer so the level builder doesn't need to know
    /// about specific camera implementations (Cinemachine, custom, etc.)
    /// </summary>
    public interface ICameraBounds
    {
        /// <summary>
        /// Sets the bounds that constrain camera movement.
        /// </summary>
        /// <param name="bounds">The bounding rect for the camera</param>
        void SetBounds(Rect bounds);

        /// <summary>
        /// Gets the current camera bounds.
        /// </summary>
        Rect GetBounds();

        /// <summary>
        /// Enables or disables bounds checking.
        /// </summary>
        void SetBoundsEnabled(bool enabled);

        /// <summary>
        /// Whether bounds checking is currently enabled.
        /// </summary>
        bool AreBoundsEnabled { get; }
    }

    /// <summary>
    /// Interface for camera controllers that support following a target.
    /// Implement this on your camera controller to allow the level builder to set the follow target.
    /// </summary>
    public interface ICameraFollow
    {
        /// <summary>
        /// Sets the target transform for the camera to follow.
        /// </summary>
        /// <param name="target">The transform to follow</param>
        void SetFollowTarget(Transform target);

        /// <summary>
        /// Gets the current follow target.
        /// </summary>
        Transform GetFollowTarget();

        /// <summary>
        /// Enables or disables following behavior.
        /// </summary>
        void SetFollowEnabled(bool enabled);

        /// <summary>
        /// Whether following is currently enabled.
        /// </summary>
        bool IsFollowEnabled { get; }
    }

    /// <summary>
    /// Interface for camera controllers that support look-at targets.
    /// </summary>
    public interface ICameraLookAt
    {
        /// <summary>
        /// Sets the target for the camera to look at.
        /// </summary>
        void SetLookAtTarget(Transform target);

        /// <summary>
        /// Gets the current look-at target.
        /// </summary>
        Transform GetLookAtTarget();
    }

    /// <summary>
    /// Combined interface for full camera control.
    /// Implement this for cameras that support all features.
    /// </summary>
    public interface ILevelCamera : ICameraBounds, ICameraFollow, ICameraLookAt
    {
        /// <summary>
        /// Resets the camera to its default state.
        /// </summary>
        void ResetCamera();

        /// <summary>
        /// Immediately snaps the camera to the follow target without smoothing.
        /// </summary>
        void SnapToTarget();
    }
}
