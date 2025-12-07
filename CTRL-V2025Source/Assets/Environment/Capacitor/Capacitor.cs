using ActionController.Scripts;
using Capacitor;
using TMPro;
using UnityEngine;

namespace Environment.Capacitor
{
    /// <summary>
    /// Capacitor acts as a bomb that starts countdown when player approaches.
    /// Can be copied/cut to "freeze in time" and pasted to resume countdown.
    /// </summary>
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(ClipboardCapabilities))]
    public class Capacitor : MonoBehaviour
    {
        [Header("Countdown Settings")]
        [SerializeField] private float countdownTime = 5f;
        [SerializeField] private float explosionRadius = 3f;
        [SerializeField] private LayerMask playerLayer;
        
        [Header("Detection Settings")]
        [SerializeField] private float activationRadius = 2f;
        
        [Header("Visual Effects")]
        [SerializeField] private ParticleSystem sparksEffect;
        [SerializeField] private GameObject explosionPrefab;
        
        [Header("Audio")]
        [SerializeField] private AudioClip tickSound;
        [SerializeField] private AudioClip explosionSound;

        [Header("Timer Display")]
        [SerializeField] private Color timerActiveColor = Color.red;
        [SerializeField] private Color timerInactiveColor = Color.gray;
        [SerializeField] private float timerOffsetY = 0.8f;
        [SerializeField] private float timerFontSize = 3f;

        [Header("Events")]
        [SerializeField] private Events_CTRLV.VoidEventChannelSO playerDeathEvent;
        
        // State tracking (serialized to preserve state when copied/cut)
        [SerializeField, HideInInspector] private float _currentCountdown;
        [SerializeField, HideInInspector] private bool _isActive;
        [SerializeField, HideInInspector] private bool _hasExploded;
        private AudioSource _audioSource;
        private CircleCollider2D _triggerCollider;

        // Freeze state for clipboard (serialized to preserve when copied/cut)
        [SerializeField, HideInInspector] private bool _isFrozen;

        private void Awake()
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
            _audioSource.spatialBlend = 1f;

            _triggerCollider = GetComponent<CircleCollider2D>();
            _triggerCollider.isTrigger = true;
            _triggerCollider.radius = activationRadius;

            CreateTimerDisplay();

            if (_currentCountdown == 0f)
            {
                _currentCountdown = countdownTime;
            }
            if (!_isActive && !_isFrozen)
            {
                _isActive = false;
                _hasExploded = false;
            }

            if (sparksEffect != null)
            {
                sparksEffect.Stop();
            }
        }

        private void CreateTimerDisplay()
        {
            Transform existingTimer = transform.Find("Timer");
            if (existingTimer != null) return;

            GameObject timerObj = new GameObject("Timer");
            timerObj.transform.SetParent(transform);
            timerObj.transform.localPosition = Vector3.zero;

            TextMeshPro tmp = timerObj.AddComponent<TextMeshPro>();
            tmp.fontSize = timerFontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = timerActiveColor;
            tmp.sortingOrder = 10;

            CapacitorTimer timer = timerObj.AddComponent<CapacitorTimer>();
            timer.SetColors(timerActiveColor, timerInactiveColor);
            timer.SetOffset(timerOffsetY);
        }

        private void Update()
        {
            if (_isActive && !_isFrozen && !_hasExploded)
            {
                float previous = _currentCountdown;
                _currentCountdown -= Time.deltaTime;

                if (Mathf.FloorToInt(previous) != Mathf.FloorToInt(_currentCountdown))
                {
                    Debug.Log($"Capacitor countdown: {Mathf.CeilToInt(_currentCountdown)}");
                }

                if (tickSound != null && Mathf.FloorToInt(previous) != Mathf.FloorToInt(_currentCountdown))
                {
                    _audioSource.PlayOneShot(tickSound, 0.5f);
                }

                if (_currentCountdown <= 0f)
                {
                    Explode();
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!_isActive && !_isFrozen && !_hasExploded && other.CompareTag("Player"))
            {
                ActivateCountdown();
            }
        }

        private void ActivateCountdown()
        {
            _isActive = true;

            if (sparksEffect != null)
            {
                sparksEffect.Play();
            }

            Debug.Log($"Capacitor activated! Exploding in {countdownTime} seconds.");
        }

        private void Explode()
        {
            if (_hasExploded) return;

            _hasExploded = true;

            Debug.Log("Capacitor exploded!");

            if (explosionSound != null)
            {
                AudioSource.PlayClipAtPoint(explosionSound, transform.position);
            }

            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

            foreach (var hit in hits)
            {
                // 🔥 Kill player with Event Channel
                if (hit.CompareTag("Player"))
                {
                    playerDeathEvent?.RaiseEvent();
                }

                // Kill enemies marked destroyable
                if (hit.CompareTag("Destroyable"))
                {
                    Destroy(hit.gameObject);
                }
            }

            Destroy(gameObject, 0.1f);
        }

        public void OnCopiedToClipboard()
        {
            _isFrozen = true;
            if (sparksEffect != null) sparksEffect.Pause();
        }

        public void OnPastedFromClipboard()
        {
            _isFrozen = false;
            if (_isActive && sparksEffect != null) sparksEffect.Play();
        }

        public void ResetToFreshState()
        {
            _currentCountdown = countdownTime;
            _isActive = false;
            _hasExploded = false;
            _isFrozen = false;

            if (sparksEffect != null)
            {
                sparksEffect.Stop();
            }
        }

        public float GetRemainingTime() => _currentCountdown;
        public float GetCountdownTime() => countdownTime;
        public bool IsActive() => _isActive;
        public void Disable() => _isFrozen = true;

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, activationRadius);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, explosionRadius);
        }
    }
}
