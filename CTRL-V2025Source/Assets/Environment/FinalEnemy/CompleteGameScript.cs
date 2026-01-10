using UnityEngine;
using UnityEngine.SceneManagement;

// Needed to load scenes

namespace Environment.FinalEnemy
{
    public class CompleteGameScript : MonoBehaviour
    {
        [SerializeField] private string sceneToLoad; // Assign the scene name in the inspector

        public void LoadFinalScene()
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}