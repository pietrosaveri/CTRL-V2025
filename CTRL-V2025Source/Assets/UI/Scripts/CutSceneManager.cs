using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI.Scripts
{
    public class CutsceneManager : MonoBehaviour
    {
        public ImageCutscene cutsceneToPlayOnStart;
        public CutscenePlayer cutscenePlayer;

        [Header("Scene Flow")]
        public string sceneToLoadAfter; // leave empty if you don't want auto-load

        bool isPlaying;

        void Start()
        {
            if (cutsceneToPlayOnStart != null)
                Play(cutsceneToPlayOnStart, sceneToLoadAfter);
        }

        public void Play(ImageCutscene cutscene, string sceneAfter = null)
        {
            if (isPlaying) return;

            isPlaying = true;
            sceneToLoadAfter = sceneAfter;

            cutscenePlayer.Play(cutscene, OnFinished);
        }

        void OnFinished()
        {
            isPlaying = false;
            LoadNextSceneIfAny();
        }

        public void Skip()
        {
            if (!isPlaying) return;

            cutscenePlayer.Skip();
            isPlaying = false;

            LoadNextSceneIfAny();
        }

        void LoadNextSceneIfAny()
        {
            if (!string.IsNullOrEmpty(sceneToLoadAfter))
            {
                SceneManager.LoadScene(sceneToLoadAfter);
            }
        }
    }
}