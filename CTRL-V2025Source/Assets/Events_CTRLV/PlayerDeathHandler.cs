using Environment;
using GameManagement.Audio;
using GameSettings;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Events_CTRLV
{
    public class PlayerDeathHandler : MonoBehaviour
    {
        [Header("Additive GameOver Scene Name")]
        [SerializeField] private string gameOverSceneName = "GameOverUI";
        
        [Header("Alternative GameOver Scene Name")]
        [SerializeField] private string alternativeGameOverSceneName = "AlternativeGameOverUI";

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
            // Stops music
            AudioManager.Instance.StopMusic();
            
            Debug.Log("Player death triggered.");
            ShowGameOverUI();
            
            AudioManager.Instance.PlayFromEvent(AudioClipEnum.Death);
        }

        private void ShowGameOverUI()
        {
            // Freeze the game
            Time.timeScale = 0f;

            // Load the additive GameOver scene
            SceneManager.LoadScene(
                KeyBindingsManager.Instance.useRealisticGameOverScreen 
                    ? alternativeGameOverSceneName 
                    : gameOverSceneName, 
                LoadSceneMode.Additive
            );
        }
    }
}