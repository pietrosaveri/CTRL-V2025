using UnityEngine;
using Events_CTRLV;

namespace LootLockerIntegration
{
    /// <summary>
    /// Bridge component that connects the existing game events to the LootLocker system.
    /// Attach this to a GameObject in your scene or add it to the Player.
    /// This listens to player death events and records them for the leaderboard.
    /// </summary>
    public class LootLockerEventBridge : MonoBehaviour
    {
        [Header("Event Channels")]
        [Tooltip("Reference to the player death event channel (VoidEventChannelSO)")]
        [SerializeField] private VoidEventChannelSO playerDeathEvent;

        [Header("Settings")]
        [SerializeField] private bool recordDeathsAutomatically = true;

        private void OnEnable()
        {
            if (playerDeathEvent != null)
            {
                playerDeathEvent.OnEventRaised += OnPlayerDeath;
            }
        }

        private void OnDisable()
        {
            if (playerDeathEvent != null)
            {
                playerDeathEvent.OnEventRaised -= OnPlayerDeath;
            }
        }

        /// <summary>
        /// Called when the player death event is raised.
        /// </summary>
        private void OnPlayerDeath()
        {
            if (recordDeathsAutomatically)
            {
                RecordDeath();
            }
        }

        /// <summary>
        /// Records a player death in the progress tracker.
        /// Can be called manually if automatic recording is disabled.
        /// </summary>
        public void RecordDeath()
        {
            if (PlayerProgressTracker.Instance != null)
            {
                PlayerProgressTracker.Instance.RecordDeath();
                Debug.Log("[EventBridge] Player death recorded");
            }
            else
            {
                Debug.LogWarning("[EventBridge] PlayerProgressTracker not available");
            }
        }

        /// <summary>
        /// Records level completion. Call this when a level is completed.
        /// </summary>
        public void RecordLevelCompleted(int level)
        {
            if (PlayerProgressTracker.Instance != null)
            {
                PlayerProgressTracker.Instance.SetLevelCompleted(level);
                Debug.Log($"[EventBridge] Level {level} completed recorded");
            }
        }

        /// <summary>
        /// Forces an immediate leaderboard update.
        /// </summary>
        public void ForceLeaderboardSync()
        {
            if (PlayerProgressTracker.Instance != null)
            {
                PlayerProgressTracker.Instance.ForceLeaderboardUpdate();
            }
        }
    }
}
