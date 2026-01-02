using UnityEngine;

namespace Environment
{
    public class Checkpoint : MonoBehaviour
    {
        public static Vector3 LastCheckpointPosition;
        public static bool IsCheckpointActive = false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatic()
        {
            IsCheckpointActive = false;
            LastCheckpointPosition = Vector3.zero;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                LastCheckpointPosition = transform.position;
                IsCheckpointActive = true;
                Debug.Log($"Checkpoint reached at: {LastCheckpointPosition}");
            }
        }
    }
}
