using System;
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
        [SerializeField] private TMP_FontAsset fontAsset;

        [Header("Events")]
        [SerializeField] private Events_CTRLV.VoidEventChannelSO playerDeathEvent;
        [SerializeField] private Events_CTRLV.VoidEventChannelSO gameCompletedEvent;
        
        // State tracking (serialized to preserve state when copied/cut)
        [SerializeField, HideInInspector] private float _currentCountdown;
        [SerializeField, HideInInspector] private bool _isActive;
        [SerializeField, HideInInspector] private bool _hasExploded;
        private AudioSource _audioSource;
        private CircleCollider2D _triggerCollider;

        // Freeze state for clipboard (serialized to preserve when copied/cut)
        [SerializeField, HideInInspector] private bool _isFrozen;

        private GameObject _timerObj;

        private void Awake()
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
            _audioSource.spatialBlend = 1f;

            _triggerCollider = GetComponent<CircleCollider2D>();
            _triggerCollider.isTrigger = true;
            _triggerCollider.radius = activationRadius;

            if (!_isFrozen)
                CreateTimerDisplay();

            if (_currentCountdown <= 0f)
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

        // private void OnEnable()
        // {
        //     _currentCountdown = countdownTime;
        //     _hasExploded = false;
        // }

        private void CreateTimerDisplay()
        {
            Transform existingTimer = transform.Find("Timer");
            if (existingTimer != null)
            {
                _timerObj = existingTimer.gameObject;
                return;
            }

            _timerObj = new GameObject("Timer");
            _timerObj.transform.SetParent(transform);
            _timerObj.transform.localPosition = Vector3.zero;

            TextMeshPro tmp = _timerObj.AddComponent<TextMeshPro>();
            tmp.font = fontAsset;
            tmp.fontSize = timerFontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = timerActiveColor;
            tmp.sortingOrder = 10;

            CapacitorTimer timer = _timerObj.AddComponent<CapacitorTimer>();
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
                // End game
                if (hit.CompareTag("FinalEnemyDestroyable"))
                {
                    gameCompletedEvent?.RaiseEvent();
                }
                
                // Kill player with Event Channel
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

            if (gameObject.activeInHierarchy)
            {
                Debug.Log("Capacitor exploded!");
                gameObject.SetActive(false);
            }
            
            Destroy(gameObject, 0.1f);
  
        }

        public float GetRemainingTime() => _currentCountdown;
        public float GetCountdownTime() => countdownTime;
        public bool IsActive() => _isActive;

        public void Disable()
        {
            _isFrozen = true;
            
            if (_timerObj == null)
            {
                Transform t = transform.Find("Timer");
                if (t != null) _timerObj = t.gameObject;
            }

            if (_timerObj != null)
                _timerObj.SetActive(false);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, activationRadius);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, explosionRadius);
        }
    }
}
