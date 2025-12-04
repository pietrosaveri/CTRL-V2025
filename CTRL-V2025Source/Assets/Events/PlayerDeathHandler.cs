using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Environment;

namespace Events
{
    public class PlayerDeathHandler : MonoBehaviour
    {
        [Header("Events")]
        [SerializeField] private UnityEvent onPlayerDeath;

        private void Start()
        {
            if (Checkpoint.IsCheckpointActive)
            {
                transform.position = Checkpoint.LastCheckpointPosition;
            }
        }

        // Called by enemies
        public void TriggerDeath()
        {
            Debug.Log("Player death");
            onPlayerDeath?.Invoke();
        }
        
        public void RestartLevel()
        {
            Debug.Log("Restarting level");
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.name);
        }
    }
}