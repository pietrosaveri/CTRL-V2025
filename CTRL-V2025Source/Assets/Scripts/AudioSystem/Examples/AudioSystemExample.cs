using UnityEngine;
using UnityEngine.UI;

namespace AudioSystem.Examples
{
    /// <summary>
    /// Example script showing how to use the automatic audio mixer system
    /// </summary>
    public class AudioSystemExample : MonoBehaviour
    {
        [Header("Test Audio Clips")]
        [SerializeField] private AudioClip testMusic;
        [SerializeField] private AudioClip testSFX;
        [SerializeField] private AudioClip testAmbient;

        [Header("UI References (Optional - for testing)")]
        [SerializeField] private Slider masterSlider;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;

        private void Start()
        {
            // Setup UI sliders if present
            SetupSliders();
        }

        private void Update()
        {
            // Test controls (remove in production)
            if (Input.GetKeyDown(KeyCode.M))
            {
                PlayTestMusic();
            }

            if (Input.GetKeyDown(KeyCode.S))
            {
                PlayTestSFX();
            }

            if (Input.GetKeyDown(KeyCode.A))
            {
                PlayTestAmbient();
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                RefreshAudioSources();
            }
        }

        private void SetupSliders()
        {
            if (AudioMixerManager.Instance == null)
                return;

            if (masterSlider != null)
            {
                masterSlider.value = AudioMixerManager.Instance.GetMasterVolume();
                masterSlider.onValueChanged.AddListener((value) =>
                {
                    AudioMixerManager.Instance.SetMasterVolume(value);
                });
            }

            if (musicSlider != null)
            {
                musicSlider.value = AudioMixerManager.Instance.GetVolume(AutoAudioMixerAssigner.AudioCategory.Music);
                musicSlider.onValueChanged.AddListener((value) =>
                {
                    AudioMixerManager.Instance.SetVolume(AutoAudioMixerAssigner.AudioCategory.Music, value);
                });
            }

            if (sfxSlider != null)
            {
                sfxSlider.value = AudioMixerManager.Instance.GetVolume(AutoAudioMixerAssigner.AudioCategory.SFX);
                sfxSlider.onValueChanged.AddListener((value) =>
                {
                    AudioMixerManager.Instance.SetVolume(AutoAudioMixerAssigner.AudioCategory.SFX, value);
                });
            }
        }

        private void PlayTestMusic()
        {
            if (testMusic == null)
            {
                Debug.LogWarning("No test music clip assigned!");
                return;
            }

            // Create a music source
            GameObject musicObj = new GameObject("TestMusic");
            AudioSource musicSource = musicObj.AddComponent<AudioSource>();
            
            // Add auto-assigner and set to Music category
            var assigner = musicObj.AddComponent<AutoAudioMixerAssigner>();
            assigner.SetCategory(AutoAudioMixerAssigner.AudioCategory.Music);
            
            musicSource.clip = testMusic;
            musicSource.loop = true;
            musicSource.Play();

            Debug.Log("Playing test music - it will automatically route through the Music mixer group");
        }

        private void PlayTestSFX()
        {
            if (testSFX == null)
            {
                Debug.LogWarning("No test SFX clip assigned!");
                return;
            }

            // Create a temporary SFX source
            GameObject sfxObj = new GameObject("TestSFX");
            AudioSource sfxSource = sfxObj.AddComponent<AudioSource>();
            
            // Add auto-assigner and set to SFX category
            var assigner = sfxObj.AddComponent<AutoAudioMixerAssigner>();
            assigner.SetCategory(AutoAudioMixerAssigner.AudioCategory.SFX);
            
            sfxSource.clip = testSFX;
            sfxSource.Play();

            // Destroy after playing
            Destroy(sfxObj, testSFX.length);

            Debug.Log("Playing test SFX - it will automatically route through the SFX mixer group");
        }

        private void PlayTestAmbient()
        {
            if (testAmbient == null)
            {
                Debug.LogWarning("No test ambient clip assigned!");
                return;
            }

            // Create an ambient source
            GameObject ambientObj = new GameObject("TestAmbient");
            AudioSource ambientSource = ambientObj.AddComponent<AudioSource>();
            
            // Add auto-assigner and set to Ambient category
            var assigner = ambientObj.AddComponent<AutoAudioMixerAssigner>();
            assigner.SetCategory(AutoAudioMixerAssigner.AudioCategory.Ambient);
            
            ambientSource.clip = testAmbient;
            ambientSource.loop = true;
            ambientSource.Play();

            Debug.Log("Playing test ambient - it will automatically route through the Ambient mixer group");
        }

        private void RefreshAudioSources()
        {
            if (AudioMixerManager.Instance != null)
            {
                AudioMixerManager.Instance.RefreshAllAudioSources();
                Debug.Log("Refreshed all audio sources");
            }
        }

        private void OnGUI()
        {
            // Simple UI for testing (can be removed)
            GUILayout.BeginArea(new Rect(10, 10, 300, 200));
            GUILayout.Label("Audio System Test Controls:");
            GUILayout.Label("M - Play Test Music");
            GUILayout.Label("S - Play Test SFX");
            GUILayout.Label("A - Play Test Ambient");
            GUILayout.Label("R - Refresh Audio Sources");
            
            if (AudioMixerManager.Instance != null)
            {
                GUILayout.Label($"\nAudio Sources Tracked: {AudioMixerManager.Instance != null}");
                var categories = AudioMixerManager.Instance.GetAvailableCategories();
                GUILayout.Label($"Mixer Groups: {categories.Count}");
            }
            else
            {
                GUILayout.Label("\nAudioMixerManager not found!");
            }
            
            GUILayout.EndArea();
        }
    }
}
