using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class FirewallResizer : MonoBehaviour
{
    public ParticleSystem particles;

    private BoxCollider2D box;

    void Update()
    {
        Vector3 s = transform.localScale;

        if (particles != null)
        {
            var shape = particles.shape;
            shape.scale = new Vector3(1f * s.x, 1f * s.y, 1f);
            particles.transform.localScale = Vector3.one;
        }
    }
}