using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace LootLockerIntegration
{
    /// <summary>
    /// UI Controller for displaying the leaderboard.
    /// Attach this to a UI panel that contains the leaderboard display.
    /// </summary>
    public class LeaderboardUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject leaderboardPanel;
        [SerializeField] private Transform entriesContainer;
        [SerializeField] private GameObject entryPrefab;
        [SerializeField] private GameObject headerRow;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button refreshButton;
        [SerializeField] private TextMeshProUGUI loadingText;
        [SerializeField] private TextMeshProUGUI errorText;

        [Header("Player Stats Display")]
        [SerializeField] private TextMeshProUGUI playerRankText;
        [SerializeField] private TextMeshProUGUI playerNameText;
        [SerializeField] private TextMeshProUGUI playerLevelText;
        [SerializeField] private TextMeshProUGUI playerDeathsText;

        [Header("Settings")]
        [SerializeField] private int maxEntriesToDisplay = 50;
        [SerializeField] private Color currentPlayerHighlightColor = new Color(0.2f, 0.6f, 1f, 0.3f);
        [SerializeField] private Color normalEntryColor = new Color(0f, 0f, 0f, 0.1f);

        private List<GameObject> _instantiatedEntries = new List<GameObject>();

        private void Awake()
        {
            if (closeButton != null)
                closeButton.onClick.AddListener(Hide);

            if (refreshButton != null)
                refreshButton.onClick.AddListener(RefreshLeaderboard);
        }

        private void OnEnable()
        {
            LeaderboardService.Instance.OnLeaderboardLoaded += OnLeaderboardLoaded;
            LeaderboardService.Instance.OnLeaderboardError += OnLeaderboardError;
        }

        private void OnDisable()
        {
            if (LeaderboardService.Instance != null)
            {
                LeaderboardService.Instance.OnLeaderboardLoaded -= OnLeaderboardLoaded;
                LeaderboardService.Instance.OnLeaderboardError -= OnLeaderboardError;
            }
        }

        /// <summary>
        /// Shows the leaderboard panel and loads data.
        /// </summary>
        public void Show()
        {
            if (leaderboardPanel != null)
                leaderboardPanel.SetActive(true);

            gameObject.SetActive(true);

            ShowLoading(true);
            HideError();
            RefreshLeaderboard();
            UpdatePlayerStats();
        }

        /// <summary>
        /// Hides the leaderboard panel.
        /// </summary>
        public void Hide()
        {
            if (leaderboardPanel != null)
                leaderboardPanel.SetActive(false);

            gameObject.SetActive(false);
        }

        /// <summary>
        /// Refreshes the leaderboard data from LootLocker.
        /// </summary>
        public void RefreshLeaderboard()
        {
            ShowLoading(true);
            HideError();
            LeaderboardService.Instance.GetLeaderboard(maxEntriesToDisplay);
        }

        /// <summary>
        /// Called when leaderboard data is loaded.
        /// </summary>
        private void OnLeaderboardLoaded(List<LeaderboardEntry> entries)
        {
            ShowLoading(false);
            PopulateLeaderboard(entries);
        }

        /// <summary>
        /// Called when there's an error loading the leaderboard.
        /// </summary>
        private void OnLeaderboardError(string error)
        {
            ShowLoading(false);
            ShowError(error);
        }

        /// <summary>
        /// Populates the leaderboard UI with entries.
        /// </summary>
        private void PopulateLeaderboard(List<LeaderboardEntry> entries)
        {
            // Clear existing entries
            
            // Show header if it exists
            if (headerRow != null)
                headerRow.SetActive(true);
            ClearEntries();

            if (entries == null || entries.Count == 0)
            {
                ShowError("No entries on the leaderboard yet. Be the first!");
                return;
            }

            foreach (var entry in entries)
            {
                CreateEntryUI(entry);
            }
        }

        /// <summary>
        /// Creates a UI element for a single leaderboard entry.
        /// </summary>
        private void CreateEntryUI(LeaderboardEntry entry)
        {
            if (entryPrefab == null || entriesContainer == null)
            {
                Debug.LogWarning("[LeaderboardUI] Entry prefab or container not assigned");
                return;
            }

            GameObject entryObj = Instantiate(entryPrefab, entriesContainer);
            _instantiatedEntries.Add(entryObj);

            // Try to find and set up the entry components
            LeaderboardEntryUI entryUI = entryObj.GetComponent<LeaderboardEntryUI>();
            if (entryUI != null)
            {
                entryUI.SetData(entry, entry.IsCurrentPlayer ? currentPlayerHighlightColor : normalEntryColor);
            }
            else
            {
                // Fallback: Try to find TextMeshProUGUI components directly
                SetupEntryFallback(entryObj, entry);
            }

            // Highlight current player
            if (entry.IsCurrentPlayer)
            {
                Image bg = entryObj.GetComponent<Image>();
                if (bg != null)
                    bg.color = currentPlayerHighlightColor;
            }
        }

        /// <summary>
        /// Fallback method to set up entry UI if LeaderboardEntryUI component is not present.
        /// </summary>
        private void SetupEntryFallback(GameObject entryObj, LeaderboardEntry entry)
        {
            var texts = entryObj.GetComponentsInChildren<TextMeshProUGUI>();
            
            if (texts.Length >= 4)
            {
                texts[0].text = $"#{entry.Rank}";
                texts[1].text = entry.PlayerName;
                texts[2].text = $"Level {entry.HighestLevel}";
                texts[3].text = $"{entry.TotalDeaths} deaths";
            }
            else if (texts.Length >= 1)
            {
                texts[0].text = $"#{entry.Rank} - {entry.PlayerName} - Level {entry.HighestLevel} - {entry.TotalDeaths} deaths";
            }
        }

        /// <summary>
        /// Clears all instantiated entry UI elements.
        /// </summary>
        private void ClearEntries()
        {
            foreach (var entry in _instantiatedEntries)
            {
                if (entry != null)
                    Destroy(entry);
            }
            _instantiatedEntries.Clear();
        }

        /// <summary>
        /// Updates the current player's stats display.
        /// </summary>
        private void UpdatePlayerStats()
        {
            if (playerNameText != null && LootLockerManager.Instance != null)
                playerNameText.text = LootLockerManager.Instance.PlayerName;

            if (PlayerProgressTracker.Instance != null)
            {
                if (playerLevelText != null)
                    playerLevelText.text = $"Level {PlayerProgressTracker.Instance.HighestLevelReached}";

                if (playerDeathsText != null)
                    playerDeathsText.text = $"{PlayerProgressTracker.Instance.TotalDeaths} deaths";
            }

            // Get player's rank
            LeaderboardService.Instance.GetPlayerRankAndNearby(0, (rank, _) =>
            {
                if (playerRankText != null)
                {
                    playerRankText.text = rank > 0 ? $"Rank #{rank}" : "Not ranked";
                }
            });
        }

        /// <summary>
        /// Shows or hides the loading indicator.
        /// </summary>
        private void ShowLoading(bool show)
        {
            if (loadingText != null)
                loadingText.gameObject.SetActive(show);
        }

        /// <summary>
        /// Shows an error message.
        /// </summary>
        private void ShowError(string message)
        {
            if (errorText != null)
            {
                errorText.text = message;
                errorText.gameObject.SetActive(true);
            }
        }

        /// <summary>
        /// Hides the error message.
        /// </summary>
        private void HideError()
        {
            if (errorText != null)
                errorText.gameObject.SetActive(false);
        }
    }
}
