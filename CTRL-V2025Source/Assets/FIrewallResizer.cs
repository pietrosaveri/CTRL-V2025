using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class FirewallResizer : MonoBehaviour
{
    public ParticleSystem particles;

    private BoxCollider2D box;

    void Awake()
    {
        box = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        Vector3 s = transform.localScale;
        
        box.size = new Vector2(1f * s.x, 1f * s.y);
        box.offset = Vector2.zero;
        
        if (particles != null)
        {
            var shape = particles.shape;
            shape.scale = new Vector3(box.size.x, box.size.y, 1f);
        }
        
        if (particles != null)
            particles.transform.localScale = Vector3.one;
    }
}