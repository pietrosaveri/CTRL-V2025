using UnityEngine;
using ActionController.Scripts;
using Events;
using TMPro;

namespace Capacitor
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
            // Setup components
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
            _audioSource.spatialBlend = 1f; // 3D sound
            
            // Setup trigger collider for player detection
            _triggerCollider = GetComponent<CircleCollider2D>();
            _triggerCollider.isTrigger = true;
            _triggerCollider.radius = activationRadius;
            
            // Create timer display if it doesn't exist
            CreateTimerDisplay();
            
            // Initialize state ONLY if not already set (when first created, not when pasted)
            if (_currentCountdown == 0f)
            {
                _currentCountdown = countdownTime;
            }
            if (!_isActive && !_isFrozen)
            {
                _isActive = false;
                _hasExploded = false;
            }
            
            // Ensure sparks are off initially
            if (sparksEffect != null)
            {
                sparksEffect.Stop();
            }
        }
        
        /// <summary>
        /// Creates the timer display as a child object
        /// </summary>
        private void CreateTimerDisplay()
        {
            // Check if timer already exists
            Transform existingTimer = transform.Find("Timer");
            if (existingTimer != null) return;
            
            // Create timer GameObject
            GameObject timerObj = new GameObject("Timer");
            timerObj.transform.SetParent(transform);
            timerObj.transform.localPosition = Vector3.zero;
            timerObj.transform.localRotation = Quaternion.identity;
            timerObj.transform.localScale = Vector3.one;
            
            // Add TextMeshPro component
            TextMeshPro tmp = timerObj.AddComponent<TextMeshPro>();
            tmp.fontSize = timerFontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = timerActiveColor;
            tmp.sortingOrder = 10; // Make sure it renders on top
            
            // Add CapacitorTimer script and configure it
            CapacitorTimer timer = timerObj.AddComponent<CapacitorTimer>();
            timer.SetColors(timerActiveColor, timerInactiveColor);
            timer.SetOffset(timerOffsetY);
        }

        private void Update()
        {
            // Only countdown if active and not frozen
            if (_isActive && !_isFrozen && !_hasExploded)
            {
                float previousCountdown = _currentCountdown;
                _currentCountdown -= Time.deltaTime;
                
                // Print countdown every second
                if (Mathf.FloorToInt(previousCountdown) != Mathf.FloorToInt(_currentCountdown))
                {
                    Debug.Log($"Capacitor countdown: {Mathf.CeilToInt(_currentCountdown)} seconds remaining");
                }
                
                // Play tick sound periodically
                if (tickSound != null && Mathf.FloorToInt(previousCountdown) != Mathf.FloorToInt(_currentCountdown))
                {
                    _audioSource.PlayOneShot(tickSound, 0.5f);
                }
                
                // Check if countdown finished
                if (_currentCountdown <= 0f)
                {
                    Explode();
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Start countdown when player enters radius
            if (!_isActive && !_isFrozen && !_hasExploded && other.CompareTag("Player"))
            {
                ActivateCountdown();
            }
        }

        /// <summary>
        /// Activates the countdown and starts emitting sparks
        /// </summary>
        private void ActivateCountdown()
        {
            _isActive = true;
            
            // Start spark particles
            if (sparksEffect != null)
            {
                sparksEffect.Play();
            }
            
            Debug.Log($"Capacitor activated! Exploding in {countdownTime} seconds.");
        }

        /// <summary>
        /// Triggers the explosion
        /// </summary>
        private void Explode()
        {
            if (_hasExploded) return;
            
            _hasExploded = true;
            
            Debug.Log("Capacitor exploded!");
            
            // Play explosion sound
            if (explosionSound != null)
            {
                AudioSource.PlayClipAtPoint(explosionSound, transform.position);
            }
            
            // Spawn explosion effect
            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }
            
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
            foreach (var hit in hits)
            {
                // Kill player
                if (hit.CompareTag("Player"))
                {
                    // Trigger player death (same approach as Projectile)
                    hit.GetComponent<PlayerDeathHandler>()?.TriggerDeath();
                }
                // Kill enemy
                if (hit.CompareTag("Destroyable"))
                {
                    Destroy(hit.gameObject);
                }
            }

            // Destroy the capacitor
            Destroy(gameObject, 0.1f);
        }

        /// <summary>
        /// Called by clipboard system when this object is cut (not copy)
        /// Freezes the countdown state
        /// </summary>
        public void OnCopiedToClipboard()
        {
            _isFrozen = true;
            
            // Stop particles while frozen
            if (sparksEffect != null)
            {
                sparksEffect.Pause();
            }
            
            Debug.Log($"Capacitor frozen at {_currentCountdown:F1} seconds remaining.");
        }

        /// <summary>
        /// Called by clipboard system when this object is pasted
        /// Resumes the countdown from where it was frozen (for cut objects)
        /// For copied objects, this unfreezes them to continue normally
        /// </summary>
        public void OnPastedFromClipboard()
        {
            _isFrozen = false;
            
            // Resume particles if active
            if (_isActive && sparksEffect != null)
            {
                sparksEffect.Play();
            }
            
            Debug.Log($"Capacitor resumed with {_currentCountdown:F1} seconds remaining.");
        }

        /// <summary>
        /// Resets capacitor to fresh, inactive state
        /// Used when creating a copy prototype so each paste is independent
        /// </summary>
        public void ResetToFreshState()
        {
            _currentCountdown = countdownTime;
            _isActive = false;
            _hasExploded = false;
            _isFrozen = false;
            
            // Stop particles
            if (sparksEffect != null)
            {
                sparksEffect.Stop();
            }
            
            Debug.Log("Capacitor reset to fresh state for copying.");
        }

        /// <summary>
        /// Returns current countdown time (useful for debugging)
        /// </summary>
        public float GetRemainingTime()
        {
            return _currentCountdown;
        }

        /// <summary>
        /// Returns the initial countdown time
        /// </summary>
        public float GetCountdownTime()
        {
            return countdownTime;
        }

        /// <summary>
        /// Returns whether the countdown is active
        /// </summary>
        public bool IsActive()
        {
            return _isActive;
        }

        /// <summary>
        /// Disables the timer 
        /// </summary>
        public void Disable()
        {
            _isActive = false;
            _isFrozen = true;
        }

        #region Gizmos
        private void OnDrawGizmosSelected()
        {
            // Draw activation radius in yellow
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, activationRadius);
            
            // Draw explosion radius in red
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, explosionRadius);
        }
        #endregion
    }
}
