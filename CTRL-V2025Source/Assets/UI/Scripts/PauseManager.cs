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
                Time.timeScale = 1f;
                IsPaused = false;
                _blockEscExit = false;
            }
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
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
            Time.timeScale = 1f;
            IsPaused = false;
        }

        public void Pause()
        {
            Time.timeScale = 0f;
            pauseMenuUI.SetActive(true);
            IsPaused = true;
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void LoadMenu(string menuSceneName)
        {
            Time.timeScale = 1f;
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
            Time.timeScale = 1f;
            IsPaused = false;
            SceneManager.LoadScene("TitleScreen");
            //Application.Quit();
        }
    }
}
