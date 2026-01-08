using UnityEngine;
using UnityEngine.Audio;

namespace AudioSystem
{
    /// <summary>
    /// Add this component to any GameObject with an AudioSource to automatically
    /// route it through the appropriate mixer group.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AutoAudioMixerAssigner : MonoBehaviour
    {
        public enum AudioCategory
        {
            Music,
            SFX,
            Ambient,
            UI,
            Voice
        }

        [SerializeField] private AudioCategory category = AudioCategory.SFX;
        
        /// <summary>
        /// Get the current audio category
        /// </summary>
        public AudioCategory Category => category;
        
        private AudioSource _audioSource;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            AssignToMixerGroup();
        }

        private void OnValidate()
        {
            // Also assign in editor when category changes
            if (Application.isPlaying)
            {
                AssignToMixerGroup();
            }
        }

        private void AssignToMixerGroup()
        {
            if (_audioSource == null)
                _audioSource = GetComponent<AudioSource>();

            // Get the mixer group from AudioManager
            var mixerGroup = AudioMixerManager.Instance?.GetMixerGroup(category);
            
            if (mixerGroup != null)
            {
                _audioSource.outputAudioMixerGroup = mixerGroup;
                Debug.Log($"[AutoAudioMixerAssigner] Assigned {gameObject.name} to {category} mixer group");
            }
            else
            {
                Debug.LogWarning($"[AutoAudioMixerAssigner] Could not find mixer group for category: {category}");
            }
        }

        /// <summary>
        /// Call this to change the category at runtime
        /// </summary>
        public void SetCategory(AudioCategory newCategory)
        {
            category = newCategory;
            AssignToMixerGroup();
        }
    }
}
