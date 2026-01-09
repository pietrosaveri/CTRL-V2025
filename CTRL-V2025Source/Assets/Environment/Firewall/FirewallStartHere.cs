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
        
        [Header("Respawn Settings")]
        [Tooltip("Distance behind the player to spawn the firewall when respawning after checkpoint")]
        [SerializeField] private float respawnDistanceBehindPlayer = 10f;
        [Tooltip("The direction the firewall spawns relative to player on respawn (negative X = left of player)")]
        [SerializeField] private Vector2 respawnDirection = Vector2.left;
        
        private bool hasTriggered = false;

        private void Start()
        {
            // Check if player respawned at a checkpoint that is past this trigger
            if (Checkpoint.IsCheckpointActive)
            {
                // If the checkpoint is past this trigger point, we need to spawn the firewall
                // We check if the checkpoint X position is greater than this trigger's X position
                // (assuming the player moves from left to right)
                if (Checkpoint.LastCheckpointPosition.x > transform.position.x)
                {
                    SpawnFirewallNearPlayer();
                    hasTriggered = true;
                }
            }
        }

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

        private void SpawnFirewallNearPlayer()
        {
            if (firewallPrefab == null)
            {
                Debug.LogError("Firewall prefab is not assigned!");
                return;
            }

            // Calculate the original Y position the firewall would spawn at
            Vector3 originalSpawnPosition = useLocalPosition 
                ? transform.position + spawnPosition 
                : spawnPosition;

            // Calculate spawn position relative to the checkpoint (where player will spawn)
            // but keep the same Y as the original spawn position
            Vector3 playerRespawnPosition = Checkpoint.LastCheckpointPosition;
            float xOffset = respawnDirection.x * respawnDistanceBehindPlayer;
            Vector3 firewallSpawnPosition = new Vector3(
                playerRespawnPosition.x + xOffset,
                originalSpawnPosition.y,
                originalSpawnPosition.z
            );

            // Spawn the firewall
            Instantiate(firewallPrefab, firewallSpawnPosition, Quaternion.identity);
            Debug.Log($"Firewall respawned near player at: {firewallSpawnPosition}");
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
