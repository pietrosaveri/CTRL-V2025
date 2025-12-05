using UnityEngine;
using UnityEngine.SceneManagement;
using Environment;

namespace Events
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