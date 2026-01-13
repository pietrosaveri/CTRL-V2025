using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI.Scripts
{
    public class CutsceneManager : MonoBehaviour
    {
        public ImageCutscene cutsceneToPlayOnStart;
        public CutscenePlayer cutscenePlayer;

        [Header("Scene Flow")]
        [SerializeField] private string sceneToLoadAfter;

        [SerializeField] private string sceneToLoadAfterAlt;

        bool isPlaying;

        void Start()
        {
            // Open Alt scene for Web version
#if UNITY_WEBGL
            if (sceneToLoadAfterAlt != null)
                sceneToLoadAfter = sceneToLoadAfterAlt;
#endif
            
            if (cutsceneToPlayOnStart != null)
                Play(cutsceneToPlayOnStart, sceneToLoadAfter);
            
            StartCoroutine(LoadScene(sceneToLoadAfter));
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

            /*if (!string.IsNullOrEmpty(sceneToLoadAfter))
            {
                SceneManager.LoadScene(sceneToLoadAfter);
            }
            else
            {
                cutscenePlayer.gameObject.SetActive(false);
            }*/
        }

        public void Skip()
        {
            if (!isPlaying) return;

            isPlaying = false;

            cutscenePlayer.Skip(OnFinished);
        }
        
        IEnumerator LoadScene(string scene)
        {
            //Begin to load the Scene you specify
            AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(scene);
            //Don't let the Scene activate until you allow it to
            asyncOperation.allowSceneActivation = false;
            Debug.Log("Pro :" + asyncOperation.progress);
            //When the load is still in progress, output the Text and progress bar
            while (!asyncOperation.isDone)
            {
                // Check if the load has finished
                if (asyncOperation.progress >= 0.9f)
                {
                    //Wait to you press the space key to activate the Scene
                    if (!isPlaying)
                        //Activate the Scene
                        asyncOperation.allowSceneActivation = true;
                }

                yield return null;
            }
        }
    }
}