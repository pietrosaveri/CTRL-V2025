using Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Events_CTRLV
{
    public class PlayerDeathHandler : MonoBehaviour
    {
        [Header("Additive GameOver Scene Name")]
        [SerializeField] private string gameOverSceneName = "GameOverUI";

        private void Start()
        {
            // Restore position if a checkpoint is active
            if (Checkpoint.IsCheckpointActive)
            {
                transform.position = Checkpoint.LastCheckpointPosition;
            }
        }

        public void TriggerDeath()
        {
            Debug.Log("Player death triggered.");
            
            // Record death for leaderboard
            RecordDeathForLeaderboard();
            
            ShowGameOverUI();
        }
        
        private void RecordDeathForLeaderboard()
        {
            // Safely record death if LootLocker integration is present
            var tracker = LootLockerIntegration.PlayerProgressTracker.Instance;
            if (tracker != null)
            {
                tracker.RecordDeath();
            }
        }

        private void ShowGameOverUI()
        {
            // Freeze the game
            Time.timeScale = 0f;

            // Load the additive GameOver scene
            SceneManager.LoadScene(gameOverSceneName, LoadSceneMode.Additive);
        }
    }
}