using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace LootLockerIntegration
{
    /// <summary>
    /// Component for individual leaderboard entry UI elements.
    /// Attach this to the leaderboard entry prefab.
    /// </summary>
    public class LeaderboardEntryUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI rankText;
        [SerializeField] private TextMeshProUGUI playerNameText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI deathsText;
        [SerializeField] private Image backgroundImage;

        /// <summary>
        /// Sets the data for this leaderboard entry.
        /// </summary>
        public void SetData(LeaderboardEntry entry, Color backgroundColor)
        {
            if (rankText != null)
                rankText.text = $"#{entry.Rank}";

            if (playerNameText != null)
                playerNameText.text = entry.PlayerName;

            if (levelText != null)
                levelText.text = $"Level {entry.HighestLevel}";

            if (deathsText != null)
                deathsText.text = $"{entry.TotalDeaths}";

            if (backgroundImage != null)
                backgroundImage.color = backgroundColor;
        }

        /// <summary>
        /// Alternative method that takes individual parameters.
        /// </summary>
        public void SetData(int rank, string playerName, int highestLevel, int totalDeaths, bool isCurrentPlayer, Color highlightColor, Color normalColor)
        {
            if (rankText != null)
                rankText.text = $"#{rank}";

            if (playerNameText != null)
                playerNameText.text = playerName;

            if (levelText != null)
                levelText.text = $"Level {highestLevel}";

            if (deathsText != null)
                deathsText.text = $"{totalDeaths}";

            if (backgroundImage != null)
                backgroundImage.color = isCurrentPlayer ? highlightColor : normalColor;
        }
    }
}
