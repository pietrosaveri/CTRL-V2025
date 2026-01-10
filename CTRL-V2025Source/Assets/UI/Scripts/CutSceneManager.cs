using UnityEngine;

namespace UI.Scripts
{
    public class CutsceneManager : MonoBehaviour
    {
        public ImageCutscene cutsceneToPlayOnStart;
        public CutscenePlayer cutscenePlayer;

        bool isPlaying;

        void Start()
        {
            if (cutsceneToPlayOnStart != null)
                Play(cutsceneToPlayOnStart);
        }

        public void Play(ImageCutscene cutscene)
        {
            if (isPlaying) return;

            isPlaying = true;
            cutscenePlayer.Play(cutscene, OnFinished);
        }

        void OnFinished()
        {
            isPlaying = false;
            // optional: notify scene, enable input, load next scene, etc.
        }

        public void Skip()
        {
            if (isPlaying)
                cutscenePlayer.Skip();
        }
    }
}