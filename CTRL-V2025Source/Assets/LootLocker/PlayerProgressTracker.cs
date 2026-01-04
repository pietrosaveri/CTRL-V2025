using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LootLockerIntegration
{
    /// <summary>
    /// Tracks player progress throughout game sessions.
    /// Tracks highest level reached and total number of deaths.
    /// Persists data locally and syncs with the leaderboard.
    /// </summary>
    public class PlayerProgressTracker : MonoBehaviour
    {
        private static PlayerProgressTracker _instance;
        public static PlayerProgressTracker Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("PlayerProgressTracker");
                    _instance = go.AddComponent<PlayerProgressTracker>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        // PlayerPrefs keys
        private const string HIGHEST_LEVEL_KEY = "Player_HighestLevel";
        private const string TOTAL_DEATHS_KEY = "Player_TotalDeaths";
        private const string CURRENT_SESSION_DEATHS_KEY = "Player_CurrentSessionDeaths";

        // Events
        public event Action<int, int> OnProgressUpdated; // highestLevel, totalDeaths
        public event Action OnDeathRecorded;

        // Progress data
        public int HighestLevelReached { get; private set; }
        public int TotalDeaths { get; private set; }
        public int CurrentSessionDeaths { get; private set; }
        public int CurrentLevel { get; private set; }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            LoadProgress();
            
            // Subscribe to scene changes to track level progression
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            
            if (_instance == this)
            {
                _instance = null;
            }
        }

        /// <summary>
        /// Loads saved progress from PlayerPrefs.
        /// </summary>
        private void LoadProgress()
        {
            HighestLevelReached = PlayerPrefs.GetInt(HIGHEST_LEVEL_KEY, 0);
            TotalDeaths = PlayerPrefs.GetInt(TOTAL_DEATHS_KEY, 0);
            CurrentSessionDeaths = 0;

            Debug.Log($"[Progress] Loaded - Highest Level: {HighestLevelReached}, Total Deaths: {TotalDeaths}");
        }

        /// <summary>
        /// Saves current progress to PlayerPrefs.
        /// </summary>
        private void SaveProgress()
        {
            PlayerPrefs.SetInt(HIGHEST_LEVEL_KEY, HighestLevelReached);
            PlayerPrefs.SetInt(TOTAL_DEATHS_KEY, TotalDeaths);
            PlayerPrefs.Save();

            Debug.Log($"[Progress] Saved - Highest Level: {HighestLevelReached}, Total Deaths: {TotalDeaths}");
        }

        /// <summary>
        /// Called when a new scene is loaded to detect level progression.
        /// </summary>
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            // Extract level number from scene name (e.g., "Level0", "Level1", etc.)
            string sceneName = scene.name;
            
            if (sceneName.StartsWith("Level"))
            {
                if (int.TryParse(sceneName.Replace("Level", ""), out int levelNumber))
                {
                    CurrentLevel = levelNumber;
                    UpdateHighestLevel(levelNumber);
                }
            }
        }

        /// <summary>
        /// Updates the highest level reached if the current level is higher.
        /// </summary>
        public void UpdateHighestLevel(int level)
        {
            if (level > HighestLevelReached)
            {
                HighestLevelReached = level;
                SaveProgress();
                UpdateLeaderboard();
                OnProgressUpdated?.Invoke(HighestLevelReached, TotalDeaths);
                
                Debug.Log($"[Progress] New highest level reached: {HighestLevelReached}");
            }
        }

        /// <summary>
        /// Records a player death. Call this when the player dies.
        /// </summary>
        public void RecordDeath()
        {
            TotalDeaths++;
            CurrentSessionDeaths++;
            SaveProgress();
            UpdateLeaderboard();
            OnDeathRecorded?.Invoke();
            OnProgressUpdated?.Invoke(HighestLevelReached, TotalDeaths);

            Debug.Log($"[Progress] Death recorded. Total: {TotalDeaths}, Session: {CurrentSessionDeaths}");
        }

        /// <summary>
        /// Manually set level completed (alternative to automatic scene detection).
        /// Use this when completing a level to ensure accurate tracking.
        /// </summary>
        public void SetLevelCompleted(int level)
        {
            CurrentLevel = level;
            UpdateHighestLevel(level);
        }

        /// <summary>
        /// Updates the leaderboard with current progress.
        /// </summary>
        private void UpdateLeaderboard()
        {
            if (LootLockerManager.Instance != null && LootLockerManager.Instance.IsPlayerReady)
            {
                LeaderboardService.Instance?.SubmitScore(HighestLevelReached, TotalDeaths);
            }
        }

        /// <summary>
        /// Forces an immediate leaderboard update.
        /// </summary>
        public void ForceLeaderboardUpdate()
        {
            UpdateLeaderboard();
        }

        /// <summary>
        /// Resets session deaths (call at start of new session if needed).
        /// </summary>
        public void ResetSessionDeaths()
        {
            CurrentSessionDeaths = 0;
        }

        /// <summary>
        /// Gets the combined score for leaderboard ranking.
        /// Higher levels = better, fewer deaths = better.
        /// Formula: (HighestLevel * 10000) - TotalDeaths
        /// This ensures level progression is prioritized over death count.
        /// </summary>
        public int GetCombinedScore()
        {
            // Multiplier ensures level is more important than deaths
            // A player at level 2 with 100 deaths still ranks higher than level 1 with 0 deaths
            return (HighestLevelReached * 10000) - TotalDeaths;
        }

        /// <summary>
        /// Clears all progress data (for debugging/testing).
        /// </summary>
        [ContextMenu("Clear Progress Data")]
        public void ClearProgressData()
        {
            PlayerPrefs.DeleteKey(HIGHEST_LEVEL_KEY);
            PlayerPrefs.DeleteKey(TOTAL_DEATHS_KEY);
            PlayerPrefs.Save();

            HighestLevelReached = 0;
            TotalDeaths = 0;
            CurrentSessionDeaths = 0;

            Debug.Log("[Progress] All progress data cleared");
        }
    }
}
