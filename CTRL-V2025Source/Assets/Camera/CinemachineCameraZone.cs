using UnityEngine;
using Unity.Cinemachine;

/// <summary>
/// Trigger zone that shifts the Cinemachine camera offset when the player enters.
/// Perfect for vertical parkour sections where you need to see more below the player.
/// Works WITH CameraPeek script - modifies its resting offset instead of fighting it.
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

    private CameraPeek _cameraPeek;
    private bool _playerInZone = false;
    private float _currentZoneOffset = 0f;
    private float _targetZoneOffset = 0f;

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
        // Find CameraPeek script (should be on the CinemachineCamera)
        _cameraPeek = FindFirstObjectByType<CameraPeek>();

        if (_cameraPeek == null)
        {
            Debug.LogError("[CinemachineCameraZone] No CameraPeek script found! This zone works with CameraPeek.");
            enabled = false;
            return;
        }

        Debug.Log($"[CinemachineCameraZone] Initialized. Zone offset: {zoneOffsetY}");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInZone = true;
            _targetZoneOffset = zoneOffsetY;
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
        if (_cameraPeek == null) return;

        // Smoothly transition the zone offset
        _currentZoneOffset = Mathf.MoveTowards(_currentZoneOffset, _targetZoneOffset, Time.deltaTime * transitionSpeed);

        // Tell CameraPeek to use this offset
        _cameraPeek.SetZoneOffset(_currentZoneOffset);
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
