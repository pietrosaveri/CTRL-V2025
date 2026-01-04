using UnityEngine;
using UnityEngine.UI;

namespace LootLockerIntegration
{
    /// <summary>
    /// Attach this to a Button to open the leaderboard.
    /// Or call OpenLeaderboard() from anywhere in your code.
    /// </summary>
    public class LeaderboardButton : MonoBehaviour
    {
        [Header("Leaderboard Reference")]
        [Tooltip("Drag the LeaderboardUI GameObject or prefab here")]
        [SerializeField] private LeaderboardUI leaderboardUI;
        
        [Header("Auto Find")]
        [Tooltip("If true, will automatically find LeaderboardUI in the scene")]
        [SerializeField] private bool autoFindLeaderboardUI = true;

        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(OpenLeaderboard);
            }
        }

        private void Start()
        {
            if (leaderboardUI == null && autoFindLeaderboardUI)
            {
                leaderboardUI = FindObjectOfType<LeaderboardUI>(true); // includeInactive = true
            }

            if (leaderboardUI == null)
            {
                Debug.LogWarning("[LeaderboardButton] No LeaderboardUI found. Please assign it in the inspector or add LeaderboardUI to your scene.");
            }
        }

        /// <summary>
        /// Opens the leaderboard. Can be called from buttons or code.
        /// </summary>
        public void OpenLeaderboard()
        {
            if (leaderboardUI != null)
            {
                leaderboardUI.Show();
                Debug.Log("[LeaderboardButton] Opening leaderboard");
            }
            else
            {
                Debug.LogError("[LeaderboardButton] Cannot open leaderboard - LeaderboardUI not found!");
            }
        }

        /// <summary>
        /// Opens the leaderboard - Static method for easy access from anywhere.
        /// </summary>
        public static void OpenLeaderboardStatic()
        {
            var leaderboardUI = FindObjectOfType<LeaderboardUI>(true);
            if (leaderboardUI != null)
            {
                leaderboardUI.Show();
            }
            else
            {
                Debug.LogError("[LeaderboardButton] Cannot open leaderboard - LeaderboardUI not found in scene!");
            }
        }
    }
}
