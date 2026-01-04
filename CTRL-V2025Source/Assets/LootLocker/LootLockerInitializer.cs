using UnityEngine;

namespace LootLockerIntegration
{
    /// <summary>
    /// Initializes and manages all LootLocker-related systems.
    /// Add this to a persistent GameObject in your first scene (like Main Menu).
    /// This will ensure all systems are initialized in the correct order.
    /// </summary>
    public class LootLockerInitializer : MonoBehaviour
    {
        private static LootLockerInitializer _instance;
        private static bool _isInitialized = false;

        [Header("Settings")]
        [SerializeField] private bool initializeOnAwake = true;
        [SerializeField] private bool showDebugLogs = true;

        private void Awake()
        {
            // Singleton pattern
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            if (initializeOnAwake && !_isInitialized)
            {
                Initialize();
            }
        }

        /// <summary>
        /// Initializes all LootLocker systems.
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized)
            {
                if (showDebugLogs)
                    Debug.Log("[LootLockerInit] Already initialized, skipping");
                return;
            }

            if (showDebugLogs)
                Debug.Log("[LootLockerInit] Initializing LootLocker systems...");

            // Initialize managers in order
            // 1. LootLockerManager handles authentication
            _ = LootLockerManager.Instance;

            // 2. PlayerProgressTracker handles progress tracking
            _ = PlayerProgressTracker.Instance;

            // 3. LeaderboardService handles leaderboard operations
            _ = LeaderboardService.Instance;

            // Subscribe to events for automatic leaderboard updates
            SetupEventSubscriptions();

            _isInitialized = true;

            if (showDebugLogs)
                Debug.Log("[LootLockerInit] All systems initialized successfully");
        }

        /// <summary>
        /// Sets up event subscriptions between systems.
        /// </summary>
        private void SetupEventSubscriptions()
        {
            // When player is authenticated and has a name, sync leaderboard
            LootLockerManager.Instance.OnPlayerNameSet += OnPlayerNameSet;
            LootLockerManager.Instance.OnAuthenticationSuccess += OnAuthSuccess;

            // When progress changes, update leaderboard
            PlayerProgressTracker.Instance.OnProgressUpdated += OnProgressUpdated;
        }

        private void OnPlayerNameSet(string name)
        {
            if (showDebugLogs)
                Debug.Log($"[LootLockerInit] Player name set: {name}. Syncing with leaderboard...");

            // Submit current progress to leaderboard
            PlayerProgressTracker.Instance.ForceLeaderboardUpdate();
        }

        private void OnAuthSuccess()
        {
            if (showDebugLogs)
                Debug.Log("[LootLockerInit] Authentication successful");

            // If player already has a name, sync leaderboard
            if (LootLockerManager.Instance.IsPlayerReady)
            {
                PlayerProgressTracker.Instance.ForceLeaderboardUpdate();
            }
        }

        private void OnProgressUpdated(int highestLevel, int totalDeaths)
        {
            if (showDebugLogs)
                Debug.Log($"[LootLockerInit] Progress updated - Level: {highestLevel}, Deaths: {totalDeaths}");
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                // Unsubscribe from events
                if (LootLockerManager.Instance != null)
                {
                    LootLockerManager.Instance.OnPlayerNameSet -= OnPlayerNameSet;
                    LootLockerManager.Instance.OnAuthenticationSuccess -= OnAuthSuccess;
                }

                if (PlayerProgressTracker.Instance != null)
                {
                    PlayerProgressTracker.Instance.OnProgressUpdated -= OnProgressUpdated;
                }
            }
        }

        /// <summary>
        /// Resets all LootLocker data (for testing/debugging).
        /// </summary>
        [ContextMenu("Reset All LootLocker Data")]
        public void ResetAllData()
        {
            LootLockerManager.Instance?.ClearPlayerData();
            PlayerProgressTracker.Instance?.ClearProgressData();
            _isInitialized = false;

            Debug.Log("[LootLockerInit] All LootLocker data has been reset");
        }

        /// <summary>
        /// Static method to check if LootLocker is initialized.
        /// </summary>
        public static bool IsInitialized => _isInitialized;
    }
}
