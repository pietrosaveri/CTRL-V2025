using UnityEngine;
using GameManagement.Audio;

namespace AudioSystem
{
    /// <summary>
    /// Bridge between the new AudioMixerManager and existing AudioManager.
    /// Add this to the same GameObject as your existing AudioManager.
    /// </summary>
    [RequireComponent(typeof(AudioManager))]
    public class AudioManagerIntegration : MonoBehaviour
    {
        private AudioManager _audioManager;
        private AudioMixerManager _mixerManager;

        private void Awake()
        {
            _audioManager = GetComponent<AudioManager>();
            
            // Wait for mixer manager to initialize
            StartCoroutine(IntegrateWithMixer());
        }

        private System.Collections.IEnumerator IntegrateWithMixer()
        {
            // Wait for AudioMixerManager to be ready
            while (AudioMixerManager.Instance == null)
            {
                yield return null;
            }

            _mixerManager = AudioMixerManager.Instance;

            // Assign existing audio sources to mixer groups
            AssignAudioSourcesToMixer();

            // Optional: Load saved volumes
            LoadSavedVolumes();
        }

        private void AssignAudioSourcesToMixer()
        {
            // Find all audio sources in the AudioManager
            var audioSources = _audioManager.GetComponents<AudioSource>();
            
            foreach (var audioSource in audioSources)
            {
                // Check if this source doesn't have an assigner yet
                if (audioSource.GetComponent<AutoAudioMixerAssigner>() == null)
                {
                    var assigner = audioSource.gameObject.AddComponent<AutoAudioMixerAssigner>();
                    
                    // Try to determine category based on source name or clip
                    if (audioSource.clip != null)
                    {
                        string clipName = audioSource.clip.name.ToLower();
                        
                        if (clipName.Contains("music") || clipName.Contains("level"))
                        {
                            assigner.SetCategory(AutoAudioMixerAssigner.AudioCategory.Music);
                        }
                        else if (clipName.Contains("sfx") || clipName.Contains("sound") || 
                                 clipName.Contains("explosion") || clipName.Contains("paste"))
                        {
                            assigner.SetCategory(AutoAudioMixerAssigner.AudioCategory.SFX);
                        }
                        else if (clipName.Contains("ambient"))
                        {
                            assigner.SetCategory(AutoAudioMixerAssigner.AudioCategory.Ambient);
                        }
                        else if (clipName.Contains("ui") || clipName.Contains("button"))
                        {
                            assigner.SetCategory(AutoAudioMixerAssigner.AudioCategory.UI);
                        }
                    }
                    else
                    {
                        // Default to SFX if we can't determine
                        assigner.SetCategory(AutoAudioMixerAssigner.AudioCategory.SFX);
                    }
                }
            }
        }

        private void LoadSavedVolumes()
        {
            // Load master volume
            if (PlayerPrefs.HasKey("MasterVolume"))
            {
                float masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
                _mixerManager.SetMasterVolume(masterVolume);
            }

            // Load music volume
            if (PlayerPrefs.HasKey("MusicVolume"))
            {
                float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
                _mixerManager.SetVolume(AutoAudioMixerAssigner.AudioCategory.Music, musicVolume);
            }

            // Load SFX volume
            if (PlayerPrefs.HasKey("SFXVolume"))
            {
                float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
                _mixerManager.SetVolume(AutoAudioMixerAssigner.AudioCategory.SFX, sfxVolume);
            }
        }

        /// <summary>
        /// Helper method to play a sound effect through the SFX category
        /// </summary>
        public void PlaySFX(AudioClip clip, float volume = 1f)
        {
            GameObject sfxObject = new GameObject($"SFX_{clip.name}");
            AudioSource source = sfxObject.AddComponent<AudioSource>();
            
            // Add auto-assigner for SFX category
            var assigner = sfxObject.AddComponent<AutoAudioMixerAssigner>();
            assigner.SetCategory(AutoAudioMixerAssigner.AudioCategory.SFX);
            
            source.clip = clip;
            source.volume = volume;
            source.Play();
            
            // Destroy after playing
            Destroy(sfxObject, clip.length);
        }

        /// <summary>
        /// Helper method to play music through the Music category
        /// </summary>
        public AudioSource PlayMusic(AudioClip clip, bool loop = true, float volume = 1f)
        {
            GameObject musicObject = new GameObject($"Music_{clip.name}");
            DontDestroyOnLoad(musicObject); // Keep music between scenes
            
            AudioSource source = musicObject.AddComponent<AudioSource>();
            
            // Add auto-assigner for Music category
            var assigner = musicObject.AddComponent<AutoAudioMixerAssigner>();
            assigner.SetCategory(AutoAudioMixerAssigner.AudioCategory.Music);
            
            source.clip = clip;
            source.loop = loop;
            source.volume = volume;
            source.Play();
            
            return source;
        }
    }
}
