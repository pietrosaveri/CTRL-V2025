using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace AudioSystem.UI
{
    /// <summary>
    /// Automatic audio settings UI that creates sliders for all available audio categories
    /// </summary>
    public class AudioSettingsUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Transform sliderContainer;
        [SerializeField] private GameObject sliderPrefab; // Optional: use a prefab for custom styling
        
        [Header("Auto-Create Settings")]
        [SerializeField] private bool autoCreateSliders = true;
        [SerializeField] private bool includeMasterSlider = true;
        
        private Dictionary<AutoAudioMixerAssigner.AudioCategory, Slider> _categorySliders = new Dictionary<AutoAudioMixerAssigner.AudioCategory, Slider>();
        private Slider _masterSlider;

        private void Start()
        {
            if (autoCreateSliders)
            {
                CreateAudioSliders();
            }
        }

        /// <summary>
        /// Automatically create sliders for all available audio categories
        /// </summary>
        public void CreateAudioSliders()
        {
            if (AudioMixerManager.Instance == null)
            {
                Debug.LogError("[AudioSettingsUI] AudioMixerManager instance not found!");
                return;
            }

            if (sliderContainer == null)
            {
                sliderContainer = transform;
            }

            // Create Master Volume slider
            if (includeMasterSlider)
            {
                _masterSlider = CreateSlider("Master Volume", AudioMixerManager.Instance.GetMasterVolume());
                _masterSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            }

            // Create sliders for each category
            var categories = AudioMixerManager.Instance.GetAvailableCategories();
            foreach (var category in categories)
            {
                float currentVolume = AudioMixerManager.Instance.GetVolume(category);
                var slider = CreateSlider($"{category} Volume", currentVolume);
                
                // Capture the category in a local variable for the lambda
                var cat = category;
                slider.onValueChanged.AddListener((value) => OnCategoryVolumeChanged(cat, value));
                
                _categorySliders[category] = slider;
            }
        }

        /// <summary>
        /// Create a slider UI element
        /// </summary>
        private Slider CreateSlider(string labelText, float initialValue)
        {
            GameObject sliderObj;

            if (sliderPrefab != null)
            {
                // Use prefab if provided
                sliderObj = Instantiate(sliderPrefab, sliderContainer);
            }
            else
            {
                // Create a simple slider from scratch
                sliderObj = new GameObject($"Slider_{labelText}");
                sliderObj.transform.SetParent(sliderContainer, false);
                
                // Add layout element for better sizing
                var layoutElement = sliderObj.AddComponent<LayoutElement>();
                layoutElement.minHeight = 50;
                layoutElement.preferredHeight = 50;

                // Create label
                var labelObj = new GameObject("Label");
                labelObj.transform.SetParent(sliderObj.transform, false);
                var labelText_tmp = labelObj.AddComponent<TextMeshProUGUI>();
                labelText_tmp.text = labelText;
                labelText_tmp.fontSize = 18;
                labelText_tmp.color = Color.white;
                
                var labelRect = labelObj.GetComponent<RectTransform>();
                labelRect.anchorMin = new Vector2(0, 0.5f);
                labelRect.anchorMax = new Vector2(0, 0.5f);
                labelRect.pivot = new Vector2(0, 0.5f);
                labelRect.anchoredPosition = new Vector2(10, 0);
                labelRect.sizeDelta = new Vector2(150, 30);

                // Create slider
                var sliderChildObj = new GameObject("Slider");
                sliderChildObj.transform.SetParent(sliderObj.transform, false);
                var slider = sliderChildObj.AddComponent<Slider>();
                
                var sliderRect = sliderChildObj.GetComponent<RectTransform>();
                sliderRect.anchorMin = new Vector2(0, 0.5f);
                sliderRect.anchorMax = new Vector2(1, 0.5f);
                sliderRect.pivot = new Vector2(0, 0.5f);
                sliderRect.anchoredPosition = new Vector2(170, 0);
                sliderRect.sizeDelta = new Vector2(-180, 20);

                // Create background
                var bgObj = new GameObject("Background");
                bgObj.transform.SetParent(sliderChildObj.transform, false);
                var bgImage = bgObj.AddComponent<Image>();
                bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
                var bgRect = bgObj.GetComponent<RectTransform>();
                bgRect.anchorMin = Vector2.zero;
                bgRect.anchorMax = Vector2.one;
                bgRect.sizeDelta = Vector2.zero;

                // Create fill area
                var fillAreaObj = new GameObject("Fill Area");
                fillAreaObj.transform.SetParent(sliderChildObj.transform, false);
                var fillAreaRect = fillAreaObj.GetComponent<RectTransform>();
                fillAreaRect.anchorMin = Vector2.zero;
                fillAreaRect.anchorMax = Vector2.one;
                fillAreaRect.sizeDelta = Vector2.zero;

                // Create fill
                var fillObj = new GameObject("Fill");
                fillObj.transform.SetParent(fillAreaObj.transform, false);
                var fillImage = fillObj.AddComponent<Image>();
                fillImage.color = new Color(0.3f, 0.8f, 0.3f, 1f);
                var fillRect = fillObj.GetComponent<RectTransform>();
                fillRect.anchorMin = Vector2.zero;
                fillRect.anchorMax = Vector2.one;
                fillRect.sizeDelta = Vector2.zero;

                // Create handle slide area
                var handleSlideAreaObj = new GameObject("Handle Slide Area");
                handleSlideAreaObj.transform.SetParent(sliderChildObj.transform, false);
                var handleSlideAreaRect = handleSlideAreaObj.GetComponent<RectTransform>();
                handleSlideAreaRect.anchorMin = Vector2.zero;
                handleSlideAreaRect.anchorMax = Vector2.one;
                handleSlideAreaRect.sizeDelta = Vector2.zero;

                // Create handle
                var handleObj = new GameObject("Handle");
                handleObj.transform.SetParent(handleSlideAreaObj.transform, false);
                var handleImage = handleObj.AddComponent<Image>();
                handleImage.color = Color.white;
                var handleRect = handleObj.GetComponent<RectTransform>();
                handleRect.sizeDelta = new Vector2(20, 20);

                // Setup slider component
                slider.fillRect = fillRect;
                slider.handleRect = handleRect;
                slider.targetGraphic = handleImage;
                slider.direction = Slider.Direction.LeftToRight;
                slider.minValue = 0f;
                slider.maxValue = 1f;
                slider.value = initialValue;

                // Create value label
                var valueObj = new GameObject("Value");
                valueObj.transform.SetParent(sliderObj.transform, false);
                var valueText = valueObj.AddComponent<TextMeshProUGUI>();
                valueText.text = $"{Mathf.RoundToInt(initialValue * 100)}%";
                valueText.fontSize = 16;
                valueText.color = Color.white;
                valueText.alignment = TextAlignmentOptions.Center;
                
                var valueRect = valueObj.GetComponent<RectTransform>();
                valueRect.anchorMin = new Vector2(1, 0.5f);
                valueRect.anchorMax = new Vector2(1, 0.5f);
                valueRect.pivot = new Vector2(1, 0.5f);
                valueRect.anchoredPosition = new Vector2(-10, 0);
                valueRect.sizeDelta = new Vector2(50, 30);

                // Update value label when slider changes
                slider.onValueChanged.AddListener((value) => 
                {
                    valueText.text = $"{Mathf.RoundToInt(value * 100)}%";
                });

                return slider;
            }

            // If using prefab, find the slider component
            return sliderObj.GetComponentInChildren<Slider>();
        }

        private void OnMasterVolumeChanged(float value)
        {
            if (AudioMixerManager.Instance != null)
            {
                AudioMixerManager.Instance.SetMasterVolume(value);
                SavePreference("MasterVolume", value);
            }
        }

        private void OnCategoryVolumeChanged(AutoAudioMixerAssigner.AudioCategory category, float value)
        {
            if (AudioMixerManager.Instance != null)
            {
                AudioMixerManager.Instance.SetVolume(category, value);
                SavePreference($"{category}Volume", value);
            }
        }

        /// <summary>
        /// Save volume preference to PlayerPrefs
        /// </summary>
        private void SavePreference(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Load saved volume preferences
        /// </summary>
        public void LoadSavedVolumes()
        {
            if (AudioMixerManager.Instance == null)
                return;

            // Load master volume
            if (PlayerPrefs.HasKey("MasterVolume"))
            {
                float masterVolume = PlayerPrefs.GetFloat("MasterVolume");
                AudioMixerManager.Instance.SetMasterVolume(masterVolume);
                if (_masterSlider != null)
                    _masterSlider.SetValueWithoutNotify(masterVolume);
            }

            // Load category volumes
            foreach (var kvp in _categorySliders)
            {
                string key = $"{kvp.Key}Volume";
                if (PlayerPrefs.HasKey(key))
                {
                    float volume = PlayerPrefs.GetFloat(key);
                    AudioMixerManager.Instance.SetVolume(kvp.Key, volume);
                    kvp.Value.SetValueWithoutNotify(volume);
                }
            }
        }

        /// <summary>
        /// Reset all volumes to default (100%)
        /// </summary>
        public void ResetToDefaults()
        {
            if (_masterSlider != null)
                _masterSlider.value = 1f;

            foreach (var slider in _categorySliders.Values)
            {
                slider.value = 1f;
            }
        }
    }
}
