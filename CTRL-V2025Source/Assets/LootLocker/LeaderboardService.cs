using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LootLocker.Requests;

namespace LootLockerIntegration
{
    /// <summary>
    /// Represents a single entry on the leaderboard.
    /// </summary>
    [Serializable]
    public class LeaderboardEntry
    {
        public int Rank;
        public string PlayerName;
        public int HighestLevel;
        public int TotalDeaths;
        public string PlayerID;
        public bool IsCurrentPlayer;

        public LeaderboardEntry(int rank, string playerName, int highestLevel, int totalDeaths, string playerId, bool isCurrentPlayer = false)
        {
            Rank = rank;
            PlayerName = playerName;
            HighestLevel = highestLevel;
            TotalDeaths = totalDeaths;
            PlayerID = playerId;
            IsCurrentPlayer = isCurrentPlayer;
        }
    }

    /// <summary>
    /// Handles all LootLocker leaderboard operations.
    /// Submits scores and retrieves leaderboard data.
    /// </summary>
    public class LeaderboardService : MonoBehaviour
    {
        private static LeaderboardService _instance;
        public static LeaderboardService Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("LeaderboardService");
                    _instance = go.AddComponent<LeaderboardService>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        // LootLocker Leaderboard Configuration
        // IMPORTANT: This key must match EXACTLY the "Key" field in your LootLocker leaderboard settings
        // NOT the "Name" field - go to LootLocker Dashboard > Game Settings > Leaderboards
        // The key is usually lowercase and may have numbers
        // Common formats: "mainleaderboard", "main_leaderboard", "leaderboard_32548"
        [Header("Leaderboard Configuration")]
        [Tooltip("MUST match the Key field in LootLocker Dashboard exactly")]
        private const string LEADERBOARD_KEY = "32548";  // Changed to ID as key - try this first
        private const int LEADERBOARD_ID = 32548;

        // Events
        public event Action<List<LeaderboardEntry>> OnLeaderboardLoaded;
        public event Action<string> OnLeaderboardError;
        public event Action OnScoreSubmitted;
        public event Action<int> OnPlayerRankReceived;

        // Cache
        private List<LeaderboardEntry> _cachedLeaderboard = new List<LeaderboardEntry>();
        public List<LeaderboardEntry> CachedLeaderboard => _cachedLeaderboard;

        private int _lastSubmittedScore = int.MinValue;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Submits the player's score to the leaderboard.
        /// Score is calculated as: (HighestLevel * 10000) - TotalDeaths
        /// Metadata stores the actual level and death values for display.
        /// </summary>
        public void SubmitScore(int highestLevel, int totalDeaths, Action<bool> callback = null)
        {
            if (!LootLockerManager.Instance.IsAuthenticated)
            {
                Debug.LogWarning("[Leaderboard] Cannot submit score - not authenticated");
                callback?.Invoke(false);
                return;
            }

            // Calculate combined score for ranking
            // Higher score = better (higher level, fewer deaths)
            int score = CalculateScore(highestLevel, totalDeaths);

            // Don't resubmit the same score
            if (score == _lastSubmittedScore)
            {
                Debug.Log("[Leaderboard] Score unchanged, skipping submission");
                callback?.Invoke(true);
                return;
            }

            // Create metadata to store actual values (for display purposes)
            string metadata = $"{highestLevel}|{totalDeaths}";

            LootLockerSDKManager.SubmitScore(
                "", // member_id is automatically set to current player
                score, 
                LEADERBOARD_KEY, 
                metadata,
                (response) =>
                {
                    if (response.success)
                    {
                        _lastSubmittedScore = score;
                        Debug.Log($"[Leaderboard] Score submitted: {score} (Level: {highestLevel}, Deaths: {totalDeaths})");
                        OnScoreSubmitted?.Invoke();
                        callback?.Invoke(true);
                    }
                    else
                    {
                        Debug.LogError($"[Leaderboard] Failed to submit score: {response.errorData?.message}");
                        OnLeaderboardError?.Invoke(response.errorData?.message ?? "Failed to submit score");
                        callback?.Invoke(false);
                    }
                });
        }

        /// <summary>
        /// Calculates the combined score for leaderboard ranking.
        /// Formula prioritizes level progression over death count.
        /// </summary>
        private int CalculateScore(int highestLevel, int totalDeaths)
        {
            // Base: level * 10000 ensures level is always more important
            // Subtract deaths so fewer deaths = higher score
            // Add 1 to level so level 0 still has positive base score
            return ((highestLevel + 1) * 10000) - Mathf.Min(totalDeaths, 9999);
        }

        /// <summary>
        /// Parses score back to level and deaths from the combined score.
        /// Fallback if metadata is not available.
        /// </summary>
        private (int level, int deaths) ParseScoreToLevelAndDeaths(int score)
        {
            int level = (score / 10000) - 1;
            int deaths = 10000 - (score % 10000);
            if (deaths == 10000) deaths = 0;
            return (Mathf.Max(0, level), Mathf.Max(0, deaths));
        }

        /// <summary>
        /// Fetches the top entries from the leaderboard.
        /// </summary>
        public void GetLeaderboard(int count = 100, Action<List<LeaderboardEntry>> callback = null)
        {
            if (!LootLockerManager.Instance.IsAuthenticated)
            {
                Debug.LogWarning("[Leaderboard] Cannot get leaderboard - not authenticated");
                callback?.Invoke(new List<LeaderboardEntry>());
                return;
            }

            LootLockerSDKManager.GetScoreList(LEADERBOARD_KEY, count, 0, (response) =>
            {
                if (response.success)
                {
                    _cachedLeaderboard.Clear();
                    string currentPlayerID = LootLockerManager.Instance.PlayerID;

                    if (response.items != null)
                    {
                        foreach (var item in response.items)
                        {
                            // Try to parse metadata for actual values
                            int highestLevel = 0;
                            int totalDeaths = 0;

                            if (!string.IsNullOrEmpty(item.metadata))
                            {
                                string[] parts = item.metadata.Split('|');
                                if (parts.Length == 2)
                                {
                                    int.TryParse(parts[0], out highestLevel);
                                    int.TryParse(parts[1], out totalDeaths);
                                }
                            }
                            else
                            {
                                // Fallback: parse from score
                                var parsed = ParseScoreToLevelAndDeaths(item.score);
                                highestLevel = parsed.level;
                                totalDeaths = parsed.deaths;
                            }

                            // Get player name from the entry
                            string playerName = item.player?.name ?? "Unknown";
                            if (string.IsNullOrEmpty(playerName) || playerName == "Unknown")
                            {
                                playerName = $"Player {item.member_id}";
                            }

                            string playerId = item.member_id;
                            bool isCurrentPlayer = playerId == currentPlayerID;

                            var entry = new LeaderboardEntry(
                                item.rank,
                                playerName,
                                highestLevel,
                                totalDeaths,
                                playerId,
                                isCurrentPlayer
                            );

                            _cachedLeaderboard.Add(entry);
                        }
                    }

                    Debug.Log($"[Leaderboard] Loaded {_cachedLeaderboard.Count} entries");
                    OnLeaderboardLoaded?.Invoke(_cachedLeaderboard);
                    callback?.Invoke(_cachedLeaderboard);
                }
                else
                {
                    Debug.LogError($"[Leaderboard] Failed to get leaderboard: {response.errorData?.message}");
                    OnLeaderboardError?.Invoke(response.errorData?.message ?? "Failed to load leaderboard");
                    callback?.Invoke(new List<LeaderboardEntry>());
                }
            });
        }

        /// <summary>
        /// Gets the current player's rank and nearby entries.
        /// </summary>
        public void GetPlayerRankAndNearby(int nearbyCount = 5, Action<int, List<LeaderboardEntry>> callback = null)
        {
            if (!LootLockerManager.Instance.IsAuthenticated)
            {
                Debug.LogWarning("[Leaderboard] Cannot get player rank - not authenticated");
                callback?.Invoke(-1, new List<LeaderboardEntry>());
                return;
            }

            LootLockerSDKManager.GetMemberRank(LEADERBOARD_KEY, LootLockerManager.Instance.PlayerID, (response) =>
            {
                if (response.success)
                {
                    int playerRank = response.rank;
                    Debug.Log($"[Leaderboard] Current player rank: {playerRank}");
                    OnPlayerRankReceived?.Invoke(playerRank);

                    // Get nearby entries
                    int offset = Mathf.Max(0, playerRank - nearbyCount - 1);
                    LootLockerSDKManager.GetScoreList(LEADERBOARD_KEY, nearbyCount * 2 + 1, offset, (nearbyResponse) =>
                    {
                        List<LeaderboardEntry> nearbyEntries = new List<LeaderboardEntry>();
                        
                        if (nearbyResponse.success && nearbyResponse.items != null)
                        {
                            foreach (var item in nearbyResponse.items)
                            {
                                int highestLevel = 0;
                                int totalDeaths = 0;

                                if (!string.IsNullOrEmpty(item.metadata))
                                {
                                    string[] parts = item.metadata.Split('|');
                                    if (parts.Length == 2)
                                    {
                                        int.TryParse(parts[0], out highestLevel);
                                        int.TryParse(parts[1], out totalDeaths);
                                    }
                                }
                                else
                                {
                                    var parsed = ParseScoreToLevelAndDeaths(item.score);
                                    highestLevel = parsed.level;
                                    totalDeaths = parsed.deaths;
                                }

                                string playerName = item.player?.name ?? $"Player {item.member_id}";
                                bool isCurrentPlayer = item.member_id == LootLockerManager.Instance.PlayerID;

                                nearbyEntries.Add(new LeaderboardEntry(
                                    item.rank,
                                    playerName,
                                    highestLevel,
                                    totalDeaths,
                                    item.member_id,
                                    isCurrentPlayer
                                ));
                            }
                        }

                        callback?.Invoke(playerRank, nearbyEntries);
                    });
                }
                else
                {
                    Debug.LogWarning($"[Leaderboard] Player not yet on leaderboard or error: {response.errorData?.message}");
                    callback?.Invoke(-1, new List<LeaderboardEntry>());
                }
            });
        }

        /// <summary>
        /// Refreshes the leaderboard cache.
        /// </summary>
        public void RefreshLeaderboard(int count = 100)
        {
            GetLeaderboard(count);
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
    }
}
