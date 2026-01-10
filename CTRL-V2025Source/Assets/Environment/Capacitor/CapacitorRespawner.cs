using System.Collections;
using UnityEngine;

namespace Environment.Capacitor
{
    /// <summary>
    /// Manages respawning of a specific Capacitor. This component survives when the capacitor is destroyed.
    /// Place this on a SEPARATE empty GameObject, not on the capacitor itself.
    /// </summary>
    public class CapacitorRespawner : MonoBehaviour
    {
        [Header("Respawn Settings")]
        [SerializeField] private float respawnDelay = 3f;
        
        [Header("References")]
        [SerializeField] private Capacitor targetCapacitor;
        [SerializeField] private GameObject capacitorPrefab;
        
        // Store original data
        private Vector3 _originalPosition;
        private Quaternion _originalRotation;
        private Vector3 _originalScale;
        private Transform _originalParent;
        private string _originalName;
        private bool _isMonitoring = false;
        
        private void Start()
        {
            if (targetCapacitor == null)
            {
                Debug.LogError("CapacitorRespawner requires a target Capacitor to be assigned!");
                enabled = false;
                return;
            }
            
            // Store original transform data from the target capacitor
            _originalPosition = targetCapacitor.transform.position;
            _originalRotation = targetCapacitor.transform.rotation;
            _originalScale = targetCapacitor.transform.localScale;
            _originalParent = targetCapacitor.transform.parent;
            _originalName = targetCapacitor.gameObject.name;
            
            // Start monitoring
            StartCoroutine(MonitorCapacitor());
        }
        
        private IEnumerator MonitorCapacitor()
        {
            _isMonitoring = true;
            
            while (true)
            {
                yield return new WaitForSeconds(0.1f); // Check every 0.1 seconds
                
                // Check if the capacitor GameObject has been destroyed
                if (targetCapacitor == null)
                {
                    Debug.Log("Capacitor destroyed detected!");
                    yield return StartCoroutine(RespawnCapacitor());
                    // After respawning, continue monitoring the new capacitor
                }
            }
        }
        
        private IEnumerator RespawnCapacitor()
        {
            Debug.Log($"Capacitor destroyed. Respawning in {respawnDelay} seconds...");
            
            // Wait for the respawn delay
            yield return new WaitForSeconds(respawnDelay);
            
            // Spawn new capacitor
            GameObject newCapacitorObj;
            
            if (capacitorPrefab != null)
            {
                // Use prefab if provided
                newCapacitorObj = Instantiate(capacitorPrefab, _originalPosition, _originalRotation, _originalParent);
                newCapacitorObj.name = _originalName; // Remove "(Clone)" suffix
            }
            else
            {
                Debug.LogWarning("No capacitor prefab assigned! Create a prefab of your capacitor for best results.");
                
                // Create a new GameObject with Capacitor component (basic fallback)
                newCapacitorObj = new GameObject(_originalName);
                newCapacitorObj.transform.position = _originalPosition;
                newCapacitorObj.transform.rotation = _originalRotation;
                newCapacitorObj.transform.SetParent(_originalParent);
                
                // Copy component (this won't copy all serialized fields perfectly)
                newCapacitorObj.AddComponent<Capacitor>();
            }
            
            newCapacitorObj.transform.localScale = _originalScale;
            
            // Update reference to track the new capacitor
            targetCapacitor = newCapacitorObj.GetComponent<Capacitor>();
            
            Debug.Log("Capacitor respawned!");
        }
    }
}