using Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Events_CTRLV
{
    public class PlayerDeathHandler : MonoBehaviour
    {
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
            RestartLevel();
        }

        private void RestartLevel()
        {
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.name);
        }
    }
}