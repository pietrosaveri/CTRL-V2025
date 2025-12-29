using UnityEngine;

namespace UnityLevelEditor.Interfaces
{
    /// <summary>
    /// Interface for objects that can be spawned or repositioned by the level builder.
    /// Implement this on prefabs that need custom initialization when placed by the level builder.
    /// </summary>
    public interface ILevelObject
    {
        /// <summary>
        /// Called after the object is instantiated/positioned by the level builder.
        /// Use this for any custom initialization that depends on level data.
        /// </summary>
        /// <param name="parameters">Custom parameters from LevelObjectData</param>
        void OnLevelBuilderSpawn(System.Collections.Generic.Dictionary<string, string> parameters);
    }

    /// <summary>
    /// Interface for objects that need to know when a level is being rebuilt.
    /// Useful for cleanup or state reset.
    /// </summary>
    public interface ILevelResetHandler
    {
        /// <summary>
        /// Called before the level is cleared/rebuilt.
        /// </summary>
        void OnLevelReset();
    }

    /// <summary>
    /// Interface for the player object to allow the level builder to reposition it.
    /// This is optional - the level builder can also just move the Transform directly.
    /// </summary>
    public interface IPlayerSpawn
    {
        /// <summary>
        /// Called when the player should be repositioned to a spawn point.
        /// </summary>
        /// <param name="position">The spawn position</param>
        /// <param name="facingRight">Whether the player should face right</param>
        void SetSpawnPosition(Vector3 position, bool facingRight);

        /// <summary>
        /// Resets the player to a clean state (useful after level rebuild).
        /// </summary>
        void ResetPlayerState();
    }
}
