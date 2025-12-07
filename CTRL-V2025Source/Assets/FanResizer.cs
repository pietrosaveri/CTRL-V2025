using UnityEngine;

public class FanResizer : MonoBehaviour
{
    [SerializeField] public ParticleSystem ps;
    private BoxCollider2D box;
    void Awake()
    {
        box = GetComponent<BoxCollider2D>();
        
        float length = box.size.y;
        float speed = ps.velocityOverLifetime.y.constant;

        float lifetime = length / speed;

        var main = ps.main;
        main.startLifetime = lifetime;

        var shape = ps.shape;
        shape.scale = new Vector3(box.size.x, 0, 1);

    }
}
