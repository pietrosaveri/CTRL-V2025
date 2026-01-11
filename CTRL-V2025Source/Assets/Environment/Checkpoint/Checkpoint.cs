using UnityEngine;
using UnityEngine.SceneManagement;

namespace Environment
{
    public class Checkpoint : MonoBehaviour
    {
        public static Vector3 LastCheckpointPosition;
        public static bool IsCheckpointActive = false;
        private static string lastSceneName = "";

        [SerializeField] private Animator animator;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetStatic()
        {
            IsCheckpointActive = false;
            LastCheckpointPosition = Vector3.zero;
            lastSceneName = "";
        }
        
        private void Awake()
        {
            // Reset checkpoint data when entering a new scene
            string currentSceneName = SceneManager.GetActiveScene().name;
            if (lastSceneName != currentSceneName)
            {
                IsCheckpointActive = false;
                LastCheckpointPosition = Vector3.zero;
                lastSceneName = currentSceneName;
                Debug.Log($"Checkpoint data reset for new scene: {currentSceneName}");
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                TutorialManager.Instance?.DisableTutorialPermanently();

                LastCheckpointPosition = transform.position;
                IsCheckpointActive = true;
                animator.SetTrigger("Activate");
                Debug.Log($"Checkpoint reached at: {LastCheckpointPosition}");
            }
        }
    }
}
