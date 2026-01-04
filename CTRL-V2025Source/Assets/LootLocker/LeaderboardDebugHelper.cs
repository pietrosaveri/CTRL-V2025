using UnityEngine;
using LootLocker.Requests;

namespace LootLockerIntegration
{
    /// <summary>
    /// Debug helper to find and test leaderboard configuration.
    /// Add this to a GameObject and check the Console for leaderboard info.
    /// </summary>
    public class LeaderboardDebugHelper : MonoBehaviour
    {
        [Header("Test These Keys")]
        [SerializeField] private string[] keysToTest = new string[] 
        { 
            "32548",
            "MainLeaderboard",
            "mainleaderboard",
            "main_leaderboard",
            "leaderboard"
        };

        [ContextMenu("List All Leaderboards")]
        public void ListAllLeaderboards()
        {
            if (!LootLockerManager.Instance.IsAuthenticated)
            {
                Debug.LogError("[Debug] Not authenticated! Wait for authentication first.");
                return;
            }

            Debug.Log("[Debug] Fetching all leaderboards...");
            
            LootLockerSDKManager.GetAllMemberRanks(10, 0, (response) =>
            {
                if (response.success)
                {
                    Debug.Log($"[Debug] Found {response.leaderboards?.Length ?? 0} leaderboards:");
                    
                    if (response.leaderboards != null)
                    {
                        foreach (var leaderboard in response.leaderboards)
                        {
                            Debug.Log($"[Debug] Leaderboard: Key='{leaderboard.leaderboard_key}' | ID={leaderboard.leaderboard_id}");
                        }
                    }
                    else
                    {
                        Debug.LogWarning("[Debug] No leaderboards found for this player yet.");
                    }
                }
                else
                {
                    Debug.LogError($"[Debug] Failed to get leaderboards: {response.errorData?.message}");
                }
            }, "");
        }

        [ContextMenu("Test Leaderboard Keys")]
        public void TestLeaderboardKeys()
        {
            if (!LootLockerManager.Instance.IsAuthenticated)
            {
                Debug.LogError("[Debug] Not authenticated! Wait for authentication first.");
                return;
            }

            Debug.Log($"[Debug] Testing {keysToTest.Length} different leaderboard keys...");
            
            foreach (string key in keysToTest)
            {
                TestSingleKey(key);
            }
        }

        private void TestSingleKey(string key)
        {
            LootLockerSDKManager.GetScoreList(key, 1, 0, (response) =>
            {
                if (response.success)
                {
                    Debug.Log($"[Debug] ✓ KEY WORKS: '{key}' - Found leaderboard!");
                }
                else
                {
                    Debug.Log($"[Debug] ✗ KEY FAILED: '{key}' - {response.errorData?.message}");
                }
            });
        }

        [ContextMenu("Submit Test Score")]
        public void SubmitTestScore()
        {
            if (!LootLockerManager.Instance.IsAuthenticated)
            {
                Debug.LogError("[Debug] Not authenticated!");
                return;
            }

            int testScore = 10000; // Level 1, 0 deaths
            
            foreach (string key in keysToTest)
            {
                LootLockerSDKManager.SubmitScore("", testScore, key, "1|0", (response) =>
                {
                    if (response.success)
                    {
                        Debug.Log($"[Debug] ✓✓✓ CORRECT KEY: '{key}' - Score submitted successfully!");
                    }
                    else
                    {
                        Debug.Log($"[Debug] ✗ '{key}' failed: {response.errorData?.message}");
                    }
                });
            }
        }

        private void Start()
        {
            // Wait for authentication then test
            if (LootLockerManager.Instance != null)
            {
                LootLockerManager.Instance.OnAuthenticationSuccess += OnAuthenticated;
            }
        }

        private void OnAuthenticated()
        {
            Debug.Log("[Debug] Authenticated! You can now:");
            Debug.Log("[Debug] 1. Right-click this component > 'List All Leaderboards'");
            Debug.Log("[Debug] 2. Right-click this component > 'Test Leaderboard Keys'");
            Debug.Log("[Debug] 3. Right-click this component > 'Submit Test Score'");
        }

        private void OnDestroy()
        {
            if (LootLockerManager.Instance != null)
            {
                LootLockerManager.Instance.OnAuthenticationSuccess -= OnAuthenticated;
            }
        }
    }
}
