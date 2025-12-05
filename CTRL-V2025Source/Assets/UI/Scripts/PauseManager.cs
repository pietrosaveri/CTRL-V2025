using UnityEngine;
using UnityEngine.SceneManagement;
using UI.Scripts; // needed for SettingsScenePopupManager

namespace UI.Scripts
{
    public class PauseManager : MonoBehaviour
    {
        public GameObject pauseMenuUI;

        public static bool IsPaused = false;

        public static bool blockEscExit = false;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                // ignore Esc if popup is open OR Esc is blocked
                if (blockEscExit)
                    return;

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

        void Pause()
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
            blockEscExit = false;
        }

        public void DisableEscExit()
        {
            blockEscExit = true;
        }

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}
