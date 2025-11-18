using UnityEngine;
using UnityEngine.SceneManagement;

namespace ActionController.Scripts
{
    public class ResetLevel : MonoBehaviour
    {
        // Update is called once per frame
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

    }
}
