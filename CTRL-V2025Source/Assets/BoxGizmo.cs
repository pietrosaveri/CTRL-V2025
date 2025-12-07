using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(BoxCollider2D))]
public class BoxGizmo : MonoBehaviour
{
    [SerializeField] private Color color = Color.red;
    private void OnDrawGizmos()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        
        Gizmos.color = color;
        
        Gizmos.matrix = Matrix4x4.TRS(
            transform.position + (Vector3)box.offset,
            transform.rotation,
            transform.lossyScale
        );
        
        Gizmos.DrawWireCube(Vector3.zero, box.size);
    }
}