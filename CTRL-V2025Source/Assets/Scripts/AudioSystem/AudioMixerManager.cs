using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using POLIMIGameCollective;

namespace AudioSystem
{
    /// <summary>
    /// Manages the audio mixer and automatically detects and routes all AudioSources
    /// through appropriate mixer groups. Add this to your AudioManager GameObject.
    /// </summary>
    public class AudioMixerManager : Singleton<AudioMixerManager>
    {
        [Header("Mixer Configuration")]
        [SerializeField] private AudioMixer audioMixer;
        
        [Header("Mixer Group Names (must match your mixer)")]
        [SerializeField] private string masterGroupName = "Master";
        [SerializeField] private string musicGroupName = "Music";
        [SerializeField] private string sfxGroupName = "SFX";
        [SerializeField] private string ambientGroupName = "Ambient";
        [SerializeField] private string uiGroupName = "UI";
        [SerializeField] private string voiceGroupName = "Voice";

        [Header("Exposed Parameters (must match your mixer)")]
        [SerializeField] private string masterVolumeParam = "MasterVolume";
        [SerializeField] private string musicVolumeParam = "MusicVolume";
        [SerializeField] private string sfxVolumeParam = "SFXVolume";
        [SerializeField] private string ambientVolumeParam = "AmbientVolume";
        [SerializeField] private string uiVolumeParam = "UIVolume";
        [SerializeField] private string voiceVolumeParam = "VoiceVolume";

        [Header("Volume Settings")]
        [Range(-80f, 20f)] public float maxDB = 0f;
        [Range(-80f, 0f)] public float minDB = -80f;

        [Header("Auto-Detection")]
        [SerializeField] private bool autoDetectOnStart = true;
        [SerializeField] private bool autoDetectNewAudioSources = true;
        [SerializeField] private float detectionInterval = 1f; // Check every second

        private Dictionary<AutoAudioMixerAssigner.AudioCategory, AudioMixerGroup> _mixerGroups;
        private Dictionary<AutoAudioMixerAssigner.AudioCategory, string> _volumeParams;
        private HashSet<AudioSource> _trackedAudioSources = new HashSet<AudioSource>();
        private float _nextDetectionTime;

        protected override void Awake()
        {
            base.Awake();
            InitializeMixerGroups();
        }

        private void Start()
        {
            if (autoDetectOnStart)
            {
                DetectAndAssignAllAudioSources();
            }
        }

        private void Update()
        {
            if (autoDetectNewAudioSources && Time.time >= _nextDetectionTime)
            {
                _nextDetectionTime = Time.time + detectionInterval;
                DetectNewAudioSources();
            }
        }

        private void InitializeMixerGroups()
        {
            if (audioMixer == null)
            {
                Debug.LogError("[AudioMixerManager] No AudioMixer assigned!");
                return;
            }

            _mixerGroups = new Dictionary<AutoAudioMixerAssigner.AudioCategory, AudioMixerGroup>();
            _volumeParams = new Dictionary<AutoAudioMixerAssigner.AudioCategory, string>();

            // Find all mixer groups
            AudioMixerGroup[] groups = audioMixer.FindMatchingGroups(string.Empty);
            
            foreach (var group in groups)
            {
                if (group.name == musicGroupName)
                {
                    _mixerGroups[AutoAudioMixerAssigner.AudioCategory.Music] = group;
                    _volumeParams[AutoAudioMixerAssigner.AudioCategory.Music] = musicVolumeParam;
                }
                else if (group.name == sfxGroupName)
                {
                    _mixerGroups[AutoAudioMixerAssigner.AudioCategory.SFX] = group;
                    _volumeParams[AutoAudioMixerAssigner.AudioCategory.SFX] = sfxVolumeParam;
                }
                else if (group.name == ambientGroupName)
                {
                    _mixerGroups[AutoAudioMixerAssigner.AudioCategory.Ambient] = group;
                    _volumeParams[AutoAudioMixerAssigner.AudioCategory.Ambient] = ambientVolumeParam;
                }
                else if (group.name == uiGroupName)
                {
                    _mixerGroups[AutoAudioMixerAssigner.AudioCategory.UI] = group;
                    _volumeParams[AutoAudioMixerAssigner.AudioCategory.UI] = uiVolumeParam;
                }
                else if (group.name == voiceGroupName)
                {
                    _mixerGroups[AutoAudioMixerAssigner.AudioCategory.Voice] = group;
                    _volumeParams[AutoAudioMixerAssigner.AudioCategory.Voice] = voiceVolumeParam;
                }
            }

            Debug.Log($"[AudioMixerManager] Initialized {_mixerGroups.Count} mixer groups");
        }

        /// <summary>
        /// Get the mixer group for a specific audio category
        /// </summary>
        public AudioMixerGroup GetMixerGroup(AutoAudioMixerAssigner.AudioCategory category)
        {
            return _mixerGroups.ContainsKey(category) ? _mixerGroups[category] : null;
        }

        /// <summary>
        /// Detect all AudioSources in the scene and assign them to mixer groups
        /// </summary>
        public void DetectAndAssignAllAudioSources()
        {
            AudioSource[] allAudioSources = FindObjectsOfType<AudioSource>(true); // Include inactive
            int assigned = 0;

            foreach (var audioSource in allAudioSources)
            {
                if (!_trackedAudioSources.Contains(audioSource))
                {
                    // Check if it already has an AutoAudioMixerAssigner
                    var assigner = audioSource.GetComponent<AutoAudioMixerAssigner>();
                    
                    if (assigner == null)
                    {
                        // Add assigner component and let it auto-assign
                        // Default to SFX if not specified
                        assigner = audioSource.gameObject.AddComponent<AutoAudioMixerAssigner>();
                        assigned++;
                    }
                    
                    _trackedAudioSources.Add(audioSource);
                }
            }

            if (assigned > 0)
            {
                Debug.Log($"[AudioMixerManager] Auto-assigned {assigned} new AudioSources to mixer groups");
            }
        }

        /// <summary>
        /// Detect only new AudioSources that weren't there before
        /// </summary>
        private void DetectNewAudioSources()
        {
            AudioSource[] allAudioSources = FindObjectsOfType<AudioSource>(true);
            
            foreach (var audioSource in allAudioSources)
            {
                if (audioSource != null && !_trackedAudioSources.Contains(audioSource))
                {
                    var assigner = audioSource.GetComponent<AutoAudioMixerAssigner>();
                    
                    if (assigner == null)
                    {
                        // New audio source detected - add assigner
                        assigner = audioSource.gameObject.AddComponent<AutoAudioMixerAssigner>();
                        Debug.Log($"[AudioMixerManager] Detected new AudioSource: {audioSource.gameObject.name}");
                    }
                    
                    _trackedAudioSources.Add(audioSource);
                }
            }
        }

        /// <summary>
        /// Set volume for a specific category (0-1 range)
        /// </summary>
        public void SetVolume(AutoAudioMixerAssigner.AudioCategory category, float volume)
        {
            if (!_volumeParams.ContainsKey(category))
            {
                Debug.LogWarning($"[AudioMixerManager] No volume parameter for category: {category}");
                return;
            }

            float dbValue = ConvertToDecibels(volume);
            audioMixer.SetFloat(_volumeParams[category], dbValue);
        }

        /// <summary>
        /// Set master volume (0-1 range)
        /// </summary>
        public void SetMasterVolume(float volume)
        {
            float dbValue = ConvertToDecibels(volume);
            audioMixer.SetFloat(masterVolumeParam, dbValue);
        }

        /// <summary>
        /// Get volume for a specific category (0-1 range)
        /// </summary>
        public float GetVolume(AutoAudioMixerAssigner.AudioCategory category)
        {
            if (!_volumeParams.ContainsKey(category))
                return 0f;

            float dbValue;
            if (audioMixer.GetFloat(_volumeParams[category], out dbValue))
            {
                return ConvertFromDecibels(dbValue);
            }

            return 0f;
        }

        /// <summary>
        /// Get master volume (0-1 range)
        /// </summary>
        public float GetMasterVolume()
        {
            float dbValue;
            if (audioMixer.GetFloat(masterVolumeParam, out dbValue))
            {
                return ConvertFromDecibels(dbValue);
            }

            return 0f;
        }

        /// <summary>
        /// Convert linear volume (0-1) to decibels
        /// </summary>
        private float ConvertToDecibels(float volume)
        {
            volume = Mathf.Clamp01(volume);
            
            if (volume <= 0f)
                return minDB;
            
            // Use logarithmic conversion for natural volume perception
            return Mathf.Lerp(minDB, maxDB, volume);
        }

        /// <summary>
        /// Convert decibels to linear volume (0-1)
        /// </summary>
        private float ConvertFromDecibels(float db)
        {
            return Mathf.InverseLerp(minDB, maxDB, db);
        }

        /// <summary>
        /// Get all audio categories that have mixer groups
        /// </summary>
        public List<AutoAudioMixerAssigner.AudioCategory> GetAvailableCategories()
        {
            return new List<AutoAudioMixerAssigner.AudioCategory>(_mixerGroups.Keys);
        }

        /// <summary>
        /// Force refresh of all audio sources
        /// </summary>
        public void RefreshAllAudioSources()
        {
            _trackedAudioSources.Clear();
            DetectAndAssignAllAudioSources();
        }

#if UNITY_EDITOR
        [ContextMenu("Detect All Audio Sources")]
        private void EditorDetectAll()
        {
            DetectAndAssignAllAudioSources();
        }

        [ContextMenu("List All Mixer Groups")]
        private void EditorListGroups()
        {
            if (audioMixer != null)
            {
                AudioMixerGroup[] groups = audioMixer.FindMatchingGroups(string.Empty);
                Debug.Log($"Found {groups.Length} mixer groups:");
                foreach (var group in groups)
                {
                    Debug.Log($"  - {group.name}");
                }
            }
        }
#endif
    }
}
