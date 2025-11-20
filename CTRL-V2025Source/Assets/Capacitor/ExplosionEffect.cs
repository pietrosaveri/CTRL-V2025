using UnityEngine;

namespace Capacitor
{
    /// <summary>
    /// Simple explosion visual effect that destroys itself after a duration
    /// </summary>
    public class ExplosionEffect : MonoBehaviour
    {
        [SerializeField] private float lifetime = 1f;
        [SerializeField] private float expandSpeed = 5f;
        [SerializeField] private float maxScale = 3f;
        
        private float _currentTime;
        private Vector3 _initialScale;
        
        private void Start()
        {
            _initialScale = transform.localScale;
            _currentTime = 0f;
        }
        
        private void Update()
        {
            _currentTime += Time.deltaTime;
            
            // Expand the explosion
            float progress = _currentTime / lifetime;
            float scale = Mathf.Lerp(_initialScale.x, maxScale, progress);
            transform.localScale = new Vector3(scale, scale, 1f);
            
            // Fade out
            SpriteRenderer sprite = GetComponent<SpriteRenderer>();
            if (sprite != null)
            {
                Color color = sprite.color;
                color.a = 1f - progress;
                sprite.color = color;
            }
            
            // Destroy when done
            if (_currentTime >= lifetime)
            {
                Destroy(gameObject);
            }
        }
    }
}
