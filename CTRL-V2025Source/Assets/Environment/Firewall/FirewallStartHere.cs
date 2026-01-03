using UnityEngine;

namespace Environment.Firewall
{
    public class FirewallStartHere : MonoBehaviour
    {
        [Header("Firewall Settings")]
        [SerializeField] private GameObject firewallPrefab;
        [SerializeField] private Vector3 spawnPosition;
        [SerializeField] private bool useLocalPosition = true;
        
        [Header("Trigger Settings")]
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private bool triggerOnce = true;
        
        private bool hasTriggered = false;

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Check if already triggered and set to trigger once
            if (hasTriggered && triggerOnce)
                return;

            // Check if the object that entered is the player
            if (other.CompareTag(playerTag))
            {
                SpawnFirewall();
                hasTriggered = true;
            }
        }

        private void SpawnFirewall()
        {
            if (firewallPrefab == null)
            {
                Debug.LogError("Firewall prefab is not assigned!");
                return;
            }

            // Calculate spawn position
            Vector3 worldSpawnPosition = useLocalPosition 
                ? transform.position + spawnPosition 
                : spawnPosition;

            // Spawn the firewall
            Instantiate(firewallPrefab, worldSpawnPosition, Quaternion.identity);
        }

        // Draw gizmo to visualize spawn position in editor
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Vector3 worldSpawnPosition = useLocalPosition 
                ? transform.position + spawnPosition 
                : spawnPosition;
            Gizmos.DrawWireSphere(worldSpawnPosition, 0.5f);
            
            // Draw trigger area
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(transform.position, transform.localScale);
        }
    }
}
