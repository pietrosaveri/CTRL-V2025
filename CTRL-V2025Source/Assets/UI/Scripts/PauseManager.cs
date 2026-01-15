using GameManagement.Audio;
using UnityEngine;
using UnityEngine.SceneManagement;
using UI.Scripts; // needed for SettingsScenePopupManager

namespace UI.Scripts
{
    public class PauseManager : MonoBehaviour
    {
        public GameObject pauseMenuUI;

        public static bool IsPaused = false;

        private static bool _blockEscExit = false;

        void OnEnable()
        {
            // Reset static state whenever a new scene loads
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Single)
            {
                FreezeState.PauseActive = false; 
                FreezeState.UpdateTimeScale();
                IsPaused = false;
                _blockEscExit = false;
            }
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                // Esc is blocked ONLY if blockEscExit is true
                if (_blockEscExit)
                    return;

                // Normal toggle of pause menu
                if (IsPaused)
                    Resume();
                else
                    Pause();
            }
        }


        public void Resume()
        {
            pauseMenuUI.SetActive(false);
            FreezeState.PauseActive = false;
            FreezeState.UpdateTimeScale();
            IsPaused = false;
            
            // Resumes the music
            AudioManager.Instance.ResumeMusic();
        }

        public void Pause()
        {
            FreezeState.PauseActive = true; 
            FreezeState.UpdateTimeScale();
            pauseMenuUI.SetActive(true);
            IsPaused = true;
            
            // Pauses the music
            AudioManager.Instance.PauseMusic();
        }

        public void Restart()
        {
            AudioManager.Instance.ClearManualMusicPause();
            AudioManager.Instance.StopMusic();
            
            TutorialManager.Instance?.ResetTutorialState(); 
            FreezeState.TutorialActive = false; 
            FreezeState.PauseActive = false; 
            FreezeState.UpdateTimeScale(); 
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void LoadMenu(string menuSceneName)
        {
            TutorialManager.Instance?.ResetTutorialState(); 
            Environment.Checkpoint.ResetStatic();
            FreezeState.TutorialActive = false; 
            FreezeState.PauseActive = false; 
            FreezeState.UpdateTimeScale(); 
            SceneManager.LoadScene(menuSceneName);
        }

        public void EnableEscExit()
        {
            _blockEscExit = false;
        }

        public void DisableEscExit()
        {
            _blockEscExit = true;
        }

        public void QuitGame()
        {
            TutorialManager.Instance?.ResetTutorialState(); 
            Environment.Checkpoint.ResetStatic();
            FreezeState.TutorialActive = false; 
            FreezeState.PauseActive = false; 
            FreezeState.UpdateTimeScale(); 
            IsPaused = false;
            AudioManager.Instance.ClearManualMusicPause();
            SceneManager.LoadScene("TitleScreen");
            //Application.Quit();
        }
    }
}
