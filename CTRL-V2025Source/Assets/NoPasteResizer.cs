using UnityEngine;

public class NoPasteResizer : MonoBehaviour
{
    private BoxCollider2D box;
    private SpriteRenderer sprite;
    void Awake()
    {
        box =  GetComponent<BoxCollider2D>();
        sprite =  GetComponent<SpriteRenderer>();
        
        box.size = transform.localScale;
        sprite.size = transform.localScale;
        
        transform.localScale = new Vector3(1f, 1f, 1f);
    }
}
