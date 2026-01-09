using UnityEngine;
using Unity.Cinemachine;

/// <summary>
/// Trigger zone that shifts the Cinemachine camera offset when the player enters.
/// Perfect for vertical parkour sections where you need to see more below the player.
/// Works independently - directly controls the CinemachinePositionComposer.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class CinemachineCameraZone : MonoBehaviour
{
    [Header("Vertical Offset Settings")]
    [Tooltip("Y offset to ADD when in this zone (negative = see more below, positive = see more above)")]
    [SerializeField] private float zoneOffsetY = -3f;

    [Header("Transition")]
    [Tooltip("How quickly to transition to zone settings")]
    [SerializeField] private float transitionSpeed = 5f;

    [Header("References (Auto-found if empty)")]
    [SerializeField] private CinemachineCamera cinemachineCamera;

    private CinemachinePositionComposer _positionComposer;
    private float _originalOffsetY;
    private bool _hasStoredOriginal = false;
    
    private bool _playerInZone = false;
    private float _currentZoneOffset = 0f;
    private float _targetZoneOffset = 0f;
    
    // Track player position to detect respawn
    private Transform _playerTransform;
    private Vector3 _lastPlayerPosition;
    private const float RESPAWN_DISTANCE_THRESHOLD = 5f;
    
    // Track if we're actively applying an offset (to know when to restore)
    private bool _isApplyingOffset = false;

    private void Awake()
    {
        // Ensure trigger is set
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnEnable()
    {
        // Reset state when enabled (handles scene reload)
        ResetZoneState();
    }
    
    private void ResetZoneState()
    {
        _playerInZone = false;
        _currentZoneOffset = 0f;
        _targetZoneOffset = 0f;
        _playerTransform = null;
        _lastPlayerPosition = Vector3.zero;
        _hasStoredOriginal = false;
        _isApplyingOffset = false;
    }

    private void Start()
    {
        FindCinemachineCamera();
    }

    private void FindCinemachineCamera()
    {
        if (cinemachineCamera == null)
        {
            cinemachineCamera = FindFirstObjectByType<CinemachineCamera>();
        }

        if (cinemachineCamera == null)
        {
            Debug.LogError("[CinemachineCameraZone] No CinemachineCamera found!");
            enabled = false;
            return;
        }

        _positionComposer = cinemachineCamera.GetCinemachineComponent(
            CinemachineCore.Stage.Body
        ) as CinemachinePositionComposer;

        if (_positionComposer == null)
        {
            Debug.LogError("[CinemachineCameraZone] CinemachineCamera needs a PositionComposer!");
            enabled = false;
            return;
        }

        Debug.Log($"[CinemachineCameraZone] Initialized. Zone offset: {zoneOffsetY}");
    }
    
    private void StoreOriginalOffset()
    {
        if (_positionComposer != null && !_hasStoredOriginal)
        {
            _originalOffsetY = _positionComposer.TargetOffset.y;
            _hasStoredOriginal = true;
            Debug.Log($"[CinemachineCameraZone] Stored original offset: {_originalOffsetY}");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Store original offset the first time player enters any zone
            StoreOriginalOffset();
            
            _playerInZone = true;
            _targetZoneOffset = zoneOffsetY;
            _playerTransform = other.transform;
            _lastPlayerPosition = _playerTransform.position;
            _isApplyingOffset = true;
            
            Debug.Log($"[CinemachineCameraZone] Player ENTERED zone '{gameObject.name}' - adding offset {zoneOffsetY}");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInZone = false;
            _targetZoneOffset = 0f;
            Debug.Log($"[CinemachineCameraZone] Player EXITED zone '{gameObject.name}' - removing offset");
        }
    }

    private void LateUpdate()
    {
        if (_positionComposer == null)
        {
            FindCinemachineCamera();
            if (_positionComposer == null) return;
        }
        
        // Detect player respawn/teleport - if player was in zone but suddenly moved far away
        if (_playerInZone && _playerTransform != null)
        {
            float distanceMoved = Vector3.Distance(_playerTransform.position, _lastPlayerPosition);
            if (distanceMoved > RESPAWN_DISTANCE_THRESHOLD)
            {
                Debug.Log($"[CinemachineCameraZone] Player teleported/respawned (moved {distanceMoved:F1} units). Resetting zone.");
                
                // Reset state and immediately restore camera
                _playerInZone = false;
                _targetZoneOffset = 0f;
                _currentZoneOffset = 0f;
                _isApplyingOffset = false;
                
                // Immediately restore original offset
                if (_hasStoredOriginal)
                {
                    Vector3 offset = _positionComposer.TargetOffset;
                    offset.y = _originalOffsetY;
                    _positionComposer.TargetOffset = offset;
                }
                return;
            }
            _lastPlayerPosition = _playerTransform.position;
        }

        // Only process if we're actively applying an offset or returning to original
        if (!_isApplyingOffset && Mathf.Abs(_currentZoneOffset) < 0.001f)
        {
            return;
        }

        // Smoothly transition the zone offset
        _currentZoneOffset = Mathf.MoveTowards(_currentZoneOffset, _targetZoneOffset, Time.deltaTime * transitionSpeed);

        // Apply the offset to the position composer
        if (_hasStoredOriginal)
        {
            Vector3 offset = _positionComposer.TargetOffset;
            offset.y = _originalOffsetY + _currentZoneOffset;
            _positionComposer.TargetOffset = offset;
        }
        
        // Check if we're done returning to original
        if (!_playerInZone && Mathf.Abs(_currentZoneOffset) < 0.001f)
        {
            _isApplyingOffset = false;
        }
    }

    private void OnDisable()
    {
        // Restore original offset when disabled
        if (_positionComposer != null && _hasStoredOriginal)
        {
            Vector3 offset = _positionComposer.TargetOffset;
            offset.y = _originalOffsetY;
            _positionComposer.TargetOffset = offset;
            Debug.Log($"[CinemachineCameraZone] Restored original offset on disable: {_originalOffsetY}");
        }
    }

    // Visual debugging in editor
    private void OnDrawGizmos()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col == null) return;

        // Cyan when idle, green when player inside
        Gizmos.color = _playerInZone ? Color.green : new Color(0f, 1f, 1f, 0.4f);
        Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);

        // Draw arrow showing camera shift direction
        Gizmos.color = Color.yellow;
        Vector3 center = col.bounds.center;
        Vector3 arrowEnd = center + Vector3.up * zoneOffsetY;
        Gizmos.DrawLine(center, arrowEnd);
    }
}
