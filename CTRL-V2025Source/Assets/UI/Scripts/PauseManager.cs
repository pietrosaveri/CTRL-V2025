using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI.Scripts
{
    public class PauseManager : MonoBehaviour
    {
        public GameObject pauseMenuUI;

        public static bool IsPaused = false;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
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

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}