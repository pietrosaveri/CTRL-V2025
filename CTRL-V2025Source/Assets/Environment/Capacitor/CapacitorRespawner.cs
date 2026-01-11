using System.Collections;
using UnityEngine;

namespace Environment.Capacitor
{
    /// <summary>
    /// Manages respawning of a specific Capacitor by instantiating from a prefab.
    /// Place this on a SEPARATE empty GameObject, not on the capacitor itself.
    /// IMPORTANT: You must create a prefab from your capacitor with all its visual components!
    /// </summary>
    public class CapacitorRespawner : MonoBehaviour
    {
        [Header("Respawn Settings")]
        [SerializeField] private float respawnDelay = 3f;
        
        [Header("References - REQUIRED")]
        [SerializeField] private GameObject capacitorPrefab;
        [Tooltip("The capacitor instance currently in the scene")]
        [SerializeField] private GameObject targetCapacitorObject;
        
        // Store original data
        private Vector3 _originalPosition;
        private Quaternion _originalRotation;
        private Vector3 _originalScale;
        private Transform _originalParent;
        private int _originalLayer;
        private string _originalTag;
        
        private void Start()
        {
            if (capacitorPrefab == null)
            {
                Debug.LogError("CapacitorRespawner ERROR: You must assign a Capacitor Prefab! Drag your capacitor prefab into the 'Capacitor Prefab' field.");
                enabled = false;
                return;
            }
            
            if (targetCapacitorObject == null)
            {
                Debug.LogError("CapacitorRespawner ERROR: You must assign the Target Capacitor Object from your scene!");
                enabled = false;
                return;
            }
            
            // Store original transform data from the target capacitor
            _originalPosition = targetCapacitorObject.transform.position;
            _originalRotation = targetCapacitorObject.transform.rotation;
            _originalScale = targetCapacitorObject.transform.localScale;
            _originalParent = targetCapacitorObject.transform.parent;
            _originalLayer = targetCapacitorObject.layer;
            _originalTag = targetCapacitorObject.tag;
            
            Debug.Log($"CapacitorRespawner initialized for capacitor at position {_originalPosition}");
            
            // Start monitoring
            StartCoroutine(MonitorCapacitor());
        }
        
        private IEnumerator MonitorCapacitor()
        {
            while (true)
            {
                yield return new WaitForSeconds(0.1f); // Check every 0.1 seconds
                
                // Check if the capacitor GameObject has been destroyed or disabled
                if (targetCapacitorObject == null || !targetCapacitorObject.activeInHierarchy)
                {
                    Debug.Log("Capacitor destroyed/disabled detected!");
                    yield return StartCoroutine(RespawnCapacitor());
                    // After respawning, continue monitoring the new capacitor
                }
            }
        }
        
        private IEnumerator RespawnCapacitor()
        {
            Debug.Log($"Capacitor will respawn in {respawnDelay} seconds...");
            
            // Wait for the respawn delay
            yield return new WaitForSeconds(respawnDelay);
            
            // Instantiate new capacitor from prefab
            GameObject newCapacitorObj = Instantiate(capacitorPrefab, _originalPosition, _originalRotation, _originalParent);
            
            // Restore original properties
            newCapacitorObj.transform.localScale = _originalScale;
            newCapacitorObj.layer = _originalLayer;
            newCapacitorObj.tag = _originalTag;
            
            // Remove "(Clone)" from name
            newCapacitorObj.name = capacitorPrefab.name;
            
            // Update reference to track the new capacitor
            targetCapacitorObject = newCapacitorObj;
            
            Debug.Log($"Capacitor respawned at {_originalPosition}!");
        }
        
        private void OnDrawGizmos()
        {
            // Show where the capacitor will respawn
            if (targetCapacitorObject != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(_originalPosition, 0.5f);
            }
        }
    }
}