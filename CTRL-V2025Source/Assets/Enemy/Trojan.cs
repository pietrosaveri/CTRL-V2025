using System.Collections;
using UnityEngine;
using ActionController.Scripts;
using Events;

namespace Enemy
{
    [RequireComponent(typeof(ClipboardCapabilities))]
    public class Trojan : MonoBehaviour
    {
        [Header("Trojan Settings")]
        [SerializeField] private float explosionDelay = 3f;
        [SerializeField] private float explosionRadius = 5f;
        [SerializeField] private LayerMask playerLayer;

        [Header("Visuals")]
        [SerializeField] private Sprite trueFormSprite;
        [SerializeField] private Color trueFormColor = Color.red;
        [SerializeField] private GameObject explosionPrefab;
        
        [Header("Audio")]
        [SerializeField] private AudioClip revealSound;
        [SerializeField] private AudioClip explosionSound;

        private bool _isActivated = false;
        private SpriteRenderer _spriteRenderer;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            // Check if this is a pasted copy
            // ClipboardSystem appends "_Copy" to pasted objects
            if (name.EndsWith("_Copy"))
            {
                ActivateTrojan();
            }
        }

        private void ActivateTrojan()
        {
            if (_isActivated) return;
            _isActivated = true;

            RevealTrueForm();
            StartCoroutine(ExplosionRoutine());
        }

        private void RevealTrueForm()
        {
            if (_spriteRenderer != null)
            {
                if (trueFormSprite != null)
                {
                    _spriteRenderer.sprite = trueFormSprite;
                }
                _spriteRenderer.color = trueFormColor;
            }

            if (revealSound != null)
            {
                AudioSource.PlayClipAtPoint(revealSound, transform.position);
            }
            
            Debug.Log("Trojan revealed!");
        }

        private IEnumerator ExplosionRoutine()
        {
            yield return new WaitForSeconds(explosionDelay);
            Explode();
        }

        private void Explode()
        {
            Debug.Log("Trojan exploded!");

            // Visuals/Audio
            if (explosionSound != null)
            {
                AudioSource.PlayClipAtPoint(explosionSound, transform.position);
            }

            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }

            // Damage Logic
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius, playerLayer);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    var deathHandler = hit.GetComponent<PlayerDeathHandler>();
                    if (deathHandler != null)
                    {
                        deathHandler.TriggerDeath();
                    }
                }
            }

            Destroy(gameObject);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, explosionRadius);
        }
    }
}
