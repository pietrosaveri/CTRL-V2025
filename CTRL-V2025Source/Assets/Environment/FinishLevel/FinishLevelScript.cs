using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Needed to load scenes

namespace Environment.FinishLevel
{
    public class FinishLevelScript : MonoBehaviour
    {
        [SerializeField] private SceneAsset sceneToLoad; // Assign the scene name in the inspector

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Check if the object that touched the trigger has the tag "Player"
            if (other.CompareTag("Player"))
            {
                // Load the specified scene
                SceneManager.LoadScene(sceneToLoad.name);
            }
        }
    }
}