using UnityEngine;

namespace LootLockerIntegration
{
    /// <summary>
    /// Opens the leaderboard when a specific key is pressed.
    /// Add this to any GameObject in your scene (like LootLockerInitializer).
    /// Default key is 'L' for Leaderboard.
    /// </summary>
    public class LeaderboardHotkey : MonoBehaviour
    {
        [Header("Hotkey Settings")]
        [SerializeField] private KeyCode leaderboardKey = KeyCode.L;
        [SerializeField] private bool enableHotkey = true;

        [Header("Leaderboard Reference")]
        [SerializeField] private LeaderboardUI leaderboardUI;

        private void Start()
        {
            if (leaderboardUI == null)
            {
                leaderboardUI = FindObjectOfType<LeaderboardUI>(true);
            }
        }

        private void Update()
        {
            // Use unscaled time so it works even when game is paused (Time.timeScale = 0)
            if (enableHotkey && Input.GetKeyDown(leaderboardKey))
            {
                ToggleLeaderboard();
            }
        }
        
        // Also check in LateUpdate as backup for paused scenarios
        private void LateUpdate()
        {
            if (enableHotkey && Input.GetKeyDown(leaderboardKey) && Time.timeScale == 0)
            {
                ToggleLeaderboard();
            }
        }

        private void ToggleLeaderboard()
        {
            if (leaderboardUI != null)
            {
                if (leaderboardUI.gameObject.activeInHierarchy)
                {
                    leaderboardUI.Hide();
                }
                else
                {
                    leaderboardUI.Show();
                }
            }
            else
            {
                Debug.LogWarning("[LeaderboardHotkey] LeaderboardUI not found in scene!");
            }
        }
    }
}
