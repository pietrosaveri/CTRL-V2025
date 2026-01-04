using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MenuManagement
{
        
    public class LevelCompletedScreen : Menu<LevelCompletedScreen>
    {
        public void OnEnable()
        {
            Time.timeScale = 0f;
            
            // Record level completion for leaderboard
            RecordLevelCompletion();
        }

        public void OnRestartPressed()
        {
            // delete the current screen
            base.OnBackPressed();
            LevelManager.ReloadLevel();
        }

        public void OnNextLevelPressed()
        {
            base.OnBackPressed();
            LevelManager.LoadNextLevel();
        }

        public void OnMainMenuPressed()
        {   
            base.OnBackPressed();
            LevelManager.LoadMainMenuLevel();
        }
        
        public void OnDisable()
        {
            Time.timeScale = 1f;
        }
        
        private void RecordLevelCompletion()
        {
            // Extract level number from current scene
            string sceneName = SceneManager.GetActiveScene().name;
            if (sceneName.StartsWith("Level"))
            {
                if (int.TryParse(sceneName.Replace("Level", ""), out int levelNumber))
                {
                    // Record completion with LootLocker
                    var tracker = LootLockerIntegration.PlayerProgressTracker.Instance;
                    if (tracker != null)
                    {
                        tracker.SetLevelCompleted(levelNumber);
                    }
                }
            }
        }

    }
}
