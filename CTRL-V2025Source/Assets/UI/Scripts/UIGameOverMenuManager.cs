using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI.Scripts
{
    public class UIGameOverMenuManager : MonoBehaviour
    {
        public void Restart()
        {
            Debug.Log("Active scene on click: " + SceneManager.GetActiveScene().name);
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void Quit()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("TitleScreen");
        }
    }
}