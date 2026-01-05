using GameManagement.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Scripts
{
    public class UIVolumeSlider : MonoBehaviour
    {
        public enum VolumeType
        {
            Master,
            Music,
            SFX
        }

        [SerializeField] private VolumeType volumeType;
        [SerializeField] private Slider slider;

        private void Awake()
        {
            if (slider == null)
                slider = GetComponent<Slider>();
        }

        private void OnEnable()
        {
            slider.onValueChanged.AddListener(OnSliderValueChanged);
        }

        private void OnDisable()
        {
            slider.onValueChanged.RemoveListener(OnSliderValueChanged);
        }

        private void Start()
        {
            // Optional: initialize slider to current value
            // If you later add PlayerPrefs, this is where you load them
            slider.value = 1f;
            ApplyVolume(slider.value);
        }

        private void OnSliderValueChanged(float value)
        {
            ApplyVolume(value);
        }

        private void ApplyVolume(float value)
        {
            if (AudioManager.Instance == null)
                return;

            switch (volumeType)
            {
                case VolumeType.Master:
                    AudioManager.Instance.SetMasterVolume(value);
                    break;

                case VolumeType.Music:
                    AudioManager.Instance.SetMusicVolume(value);
                    break;

                case VolumeType.SFX:
                    AudioManager.Instance.SetSfxVolume(value);
                    break;
            }
        }
    }
}