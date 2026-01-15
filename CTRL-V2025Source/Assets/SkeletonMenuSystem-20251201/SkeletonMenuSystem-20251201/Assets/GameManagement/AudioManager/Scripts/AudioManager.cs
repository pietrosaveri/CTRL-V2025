using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using POLIMIGameCollective;
using UnityEngine.Serialization;

namespace GameManagement.Audio
{
    public class AudioManager : Singleton<AudioManager>
    {
        [SerializeField] public AudioMixer audioMixer; 

        [SerializeField] private AudioSource musicSource;

        [SerializeField] private AudioSource sfxSource;

        [FormerlySerializedAs("soundBank")] [SerializeField] private SoundBankSO soundBankSo;

        [FormerlySerializedAs("audioManagerSettings")] [SerializeField] public AudioManagerSettingsSO audioManagerSettingsSo;

        [SerializeField] private bool useMixer = true;

        [SerializeField] private AudioClip level1Music;
        [SerializeField] private AudioClip level2Music;
        [SerializeField] private AudioClip level3Music;
        [SerializeField] private AudioClip level4Music;
        
        [SerializeField] private AudioClip menuMusic;

        [SerializeField] private AudioClip[] walkSounds;
        [SerializeField] private AudioClip[] jumpSounds;
        [SerializeField] private AudioClip deathSound;
        [SerializeField] private AudioClip copySound;
        [SerializeField] private AudioClip pasteSound;
        [SerializeField] private AudioClip cutSound;
        [SerializeField] private AudioClip undoSound;
        [SerializeField] private AudioClip fixBugSound;
        [SerializeField] private AudioClip winSound;
        
        private bool isManuallyPaused = false;
        
        
        public void SetMasterVolume(float volume)
        {
            if (useMixer)
            {
                // volume for AudioSource is between 0 and 1, 
                // it is from -80 to -20 in the mixer and must be normalized
                float mixerVolume = AudioManager.SliderToDB(volume, audioManagerSettingsSo.MasterMaxDb);
                audioMixer.SetFloat ("MasterVolume", mixerVolume);
            }
            else
            {
                // there is no master volume without mixer
            }
        }

        public void SetMusicVolume(float volume)
        {
            if (musicSource == null) 
                return;
            
            if (useMixer)
            {
                float mixerVolume = AudioManager.SliderToDB(volume, audioManagerSettingsSo.MusicMaxDb);
                audioMixer.SetFloat ("MusicVolume", mixerVolume);
            }
            else
            {
                volume = Mathf.Clamp(volume, 0f, 1f);
                musicSource.volume = volume;
            }
        }

        public void SetSfxVolume(float volume)
        {
            if (useMixer)
            {
                float mixerVolume = AudioManager.SliderToDB(volume, audioManagerSettingsSo.SfxMaxDb);
                audioMixer.SetFloat ("SFXVolume", mixerVolume);
            }
            else
            {
                volume = Mathf.Clamp(volume, 0f, 1f);
                sfxSource.volume = volume;
            }
        }
        
        void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            PlayMusicForScene(scene.name);
        }

        private void PlayMusicForScene(string sceneName)
        {
            if (isManuallyPaused)
                return;

            AudioClip clip = GetMusicClipForScene(sceneName);
            // If scene has no music, stop current track
            if (clip == null)
            {
                if (musicSource != null && musicSource.isPlaying)
                    musicSource.Stop();
                
                if (musicSource != null)
                    musicSource.clip = null;
                
                return;
            }

            if (musicSource.clip == clip && musicSource.isPlaying)
                return;

            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }

        private AudioClip GetMusicClipForScene(string sceneName)
        {
            switch (sceneName)
            {
                case "TitleScreen":
                    return menuMusic;

                case "DemoLevel1":
                    return level1Music;

                case "DemoLevel2":
                    return level2Music;

                case "DemoLevel3":
                    return level3Music;

                case "DemoLevel4":
                    return level4Music;

                case "CutSceneLevel1" 
                    or "CutSceneLevel2" 
                    or "CutSceneLevel3" 
                    or "CutSceneLevel4"
                    or "GameOverScene"
                    or "GameOverScene_Realistic":
                    return null;

                default:
                    return menuMusic;
            }
        }


        // Start is called before the first frame update
        private void Start()
        {
            PlayMusicForScene(SceneManager.GetActiveScene().name);
        }

        public void PlayMenuMusicLoop()
        {
            musicSource.clip = soundBankSo.GetMenuMusicLoop();
            musicSource.loop = true;
            musicSource.Play();
        }

        public void PlayGameMusicLoop()
        {
            musicSource.clip = soundBankSo.GetGameMusicLoop();
            musicSource.loop = true;
            musicSource.Play();
        }

        public void PlayFireSfx()
        {
            sfxSource.PlayOneShot(soundBankSo.GetFireSfx());
        }

        // convert the slider values between 0 and 1 to db values
        // minDB should always be at -80 (silence)
        public static float SliderToDB(float volume, float maxDB=-10, float minDB=-80)
        {
            float dbRange = maxDB - minDB;
            return minDB + volume * dbRange;
        }
        
        public static float DBToSlider(float db, float maxDB = -10, float minDB = -80)
        {
            float dbRange = maxDB - minDB;
            return (db - minDB) / dbRange;
        }

        
        public void PlayFromEvent(AudioClipEnum sound)
        {
            switch (sound)
            {
                case AudioClipEnum.Fire:
                    PlayFireSfx();
                    break;
                case AudioClipEnum.MenuBackgroundMusic:
                    PlayMenuMusicLoop();
                    break;
                case AudioClipEnum.GameplayBackgroundMusic:
                    PlayGameMusicLoop();
                    break;
                case AudioClipEnum.Walk:
                    if (walkSounds == null || walkSounds.Length == 0) return;
                    sfxSource.PlayOneShot(walkSounds[UnityEngine.Random.Range(0, walkSounds.Length)]);
                    break;
                case AudioClipEnum.Jump:
                    if (jumpSounds == null || jumpSounds.Length == 0) return;
                    sfxSource.PlayOneShot(jumpSounds[UnityEngine.Random.Range(0, jumpSounds.Length)]);
                    break;
                case AudioClipEnum.Death:
                    if (deathSound)
                        sfxSource.PlayOneShot(deathSound);
                    break;
                case AudioClipEnum.Copy:
                    if (copySound)
                        sfxSource.PlayOneShot(copySound);
                    break;
                case AudioClipEnum.Paste:
                    if (pasteSound)
                        sfxSource.PlayOneShot(pasteSound);
                    break;
                case AudioClipEnum.Cut:
                    if (cutSound)
                        sfxSource.PlayOneShot(cutSound);
                    break;
                case AudioClipEnum.Undo:
                    if (undoSound)
                        sfxSource.PlayOneShot(undoSound);
                    break;
                case AudioClipEnum.FixBug:
                    if (fixBugSound)
                        sfxSource.PlayOneShot(fixBugSound);
                    break;
                case AudioClipEnum.Win:
                    if (winSound)
                        sfxSource.PlayOneShot(winSound);
                    break;
            }
            
        }
        
        public void StopMusic()
        {
            isManuallyPaused = false;

            if (musicSource != null)
                musicSource.Stop();
        }


        public void PauseMusic()
        {
            if (musicSource == null || !musicSource.isPlaying)
                return;

            isManuallyPaused = true;

            if (musicSource.clip != null)
            {
                musicSource.Pause();
            }
        }

        public void ResumeMusic()
        {
            if (!isManuallyPaused)
                return;

            isManuallyPaused = false;

            if (musicSource.clip != null)
                musicSource.UnPause();
        }

        public void ClearManualMusicPause()
        {
            isManuallyPaused = false;
        }

    }
}

