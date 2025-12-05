using UnityEngine;

public class WaypointGizmo : MonoBehaviour
{
    [SerializeField] public float radius = 0.5f;
    [SerializeField] public Color color = Color.yellow;
    private void OnDrawGizmos()
    {
        Gizmos.color = color;
        Gizmos.DrawSphere(transform.position, radius);
    }
}
