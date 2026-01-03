using UnityEngine;
using Unity.Cinemachine;

/// <summary>
/// Trigger zone that shifts the Cinemachine camera offset when the player enters.
/// Perfect for vertical parkour sections where you need to see more below the player.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class CinemachineCameraZone : MonoBehaviour
{
    [Header("Cinemachine Reference")]
    [Tooltip("The Cinemachine Camera to modify (will auto-find if null)")]
    [SerializeField] private CinemachineCamera targetCamera;

    [Header("Vertical Offset Settings")]
    [Tooltip("Y offset when in this zone (negative = see more below, positive = see more above)")]
    [SerializeField] private float targetOffsetY = -3f;

    [Header("Transition")]
    [Tooltip("How quickly to transition to zone settings")]
    [SerializeField] private float transitionSpeed = 3f;

    private CinemachinePositionComposer _positionComposer;
    private float _originalOffsetY;
    private bool _playerInZone = false;
    
    private float _currentOffsetY;

    private void Awake()
    {
        // Ensure trigger is set
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void Start()
    {
        // Auto-find camera if not assigned
        if (targetCamera == null)
        {
            targetCamera = FindFirstObjectByType<CinemachineCamera>();
        }

        if (targetCamera == null)
        {
            Debug.LogError("[CinemachineCameraZone] No CinemachineCamera found!");
            enabled = false;
            return;
        }

        // Get the PositionComposer component
        _positionComposer = targetCamera.GetCinemachineComponent(CinemachineCore.Stage.Body) as CinemachinePositionComposer;

        if (_positionComposer == null)
        {
            Debug.LogError("[CinemachineCameraZone] CinemachineCamera needs a PositionComposer!");
            enabled = false;
            return;
        }

        // Store original values
        _originalOffsetY = _positionComposer.TargetOffset.y;
        _currentOffsetY = _originalOffsetY;

        Debug.Log($"[CinemachineCameraZone] Initialized. Original offset Y: {_originalOffsetY}");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInZone = true;
            Debug.Log($"[CinemachineCameraZone] Player ENTERED zone '{gameObject.name}' - shifting camera offset to {targetOffsetY}");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInZone = false;
            Debug.Log($"[CinemachineCameraZone] Player EXITED zone '{gameObject.name}' - returning to original offset {_originalOffsetY}");
        }
    }

    private void Update()
    {
        if (_positionComposer == null) return;

        float goalOffsetY = _playerInZone ? targetOffsetY : _originalOffsetY;

        // Smoothly interpolate offset
        _currentOffsetY = Mathf.Lerp(_currentOffsetY, goalOffsetY, Time.deltaTime * transitionSpeed);

        // Apply the offset
        Vector3 offset = _positionComposer.TargetOffset;
        offset.y = _currentOffsetY;
        _positionComposer.TargetOffset = offset;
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
        Vector3 arrowEnd = center + Vector3.up * targetOffsetY;
        Gizmos.DrawLine(center, arrowEnd);
    }
}
