using UnityEngine;
using UnityEngine.Video;

namespace UI.Scripts
{
    public class VideoSetup : MonoBehaviour
    {
        public VideoPlayer videoPlayer;
        public string videoFileName; // just the file name

        void Awake()
        {
            // Prepend StreamingAssets path
            videoPlayer.url = System.IO.Path.Combine(Application.streamingAssetsPath, videoFileName);
            videoPlayer.Play();
        }
    }
}