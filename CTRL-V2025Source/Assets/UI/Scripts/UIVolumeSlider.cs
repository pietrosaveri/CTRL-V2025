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
            if (AudioManager.Instance == null) return;

            float dbValue = 0f;
            float sliderValue = 1f;

            switch (volumeType)
            {
                case VolumeType.Master:
                    AudioManager.Instance.audioMixer.GetFloat("MasterVolume", out dbValue);
                    sliderValue = AudioManager.DBToSlider(dbValue, 
                        AudioManager.Instance.audioManagerSettingsSo.MasterMaxDb);
                    break;

                case VolumeType.Music:
                    AudioManager.Instance.audioMixer.GetFloat("MusicVolume", out dbValue);
                    sliderValue = AudioManager.DBToSlider(dbValue, 
                        AudioManager.Instance.audioManagerSettingsSo.MusicMaxDb);
                    break;

                case VolumeType.SFX:
                    AudioManager.Instance.audioMixer.GetFloat("SFXVolume", out dbValue);
                    sliderValue = AudioManager.DBToSlider(dbValue, 
                        AudioManager.Instance.audioManagerSettingsSo.SfxMaxDb);
                    break;
            }

            slider.SetValueWithoutNotify(sliderValue);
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