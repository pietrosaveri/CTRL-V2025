using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Scripts
{
    public class CutscenePlayer : MonoBehaviour
    {
        [Header("UI")]
        public Image imageA;
        public Image imageB;

        CanvasGroup groupA;
        CanvasGroup groupB;

        Coroutine playRoutine;

        void Awake()
        {
            groupA = imageA.GetComponent<CanvasGroup>();
            groupB = imageB.GetComponent<CanvasGroup>();
        }

        public void Play(ImageCutscene cutscene, System.Action onFinished = null)
        {
            gameObject.SetActive(true);

            if (playRoutine != null)
                StopCoroutine(playRoutine);

            playRoutine = StartCoroutine(PlayRoutine(cutscene, onFinished));
        }

        public void Skip()
        {
            if (playRoutine != null)
                StopCoroutine(playRoutine);

            Finish();
        }

        IEnumerator PlayRoutine(ImageCutscene cutscene, System.Action onFinished)
        {
            bool useA = true;

            imageA.sprite = cutscene.images[0];
            groupA.alpha = 1;
            groupB.alpha = 0;

            yield return new WaitForSeconds(cutscene.imageDuration);

            for (int i = 1; i < cutscene.images.Count; i++)
            {
                Image inImg  = useA ? imageB : imageA;
                Image outImg = useA ? imageA : imageB;

                CanvasGroup inG  = useA ? groupB : groupA;
                CanvasGroup outG = useA ? groupA : groupB;

                inImg.sprite = cutscene.images[i];
                yield return Fade(outG, inG, cutscene.fadeDuration);

                yield return new WaitForSeconds(cutscene.imageDuration);
                useA = !useA;
            }

            Finish();
            onFinished?.Invoke();
        }

        IEnumerator Fade(CanvasGroup outG, CanvasGroup inG, float t)
        {
            float e = 0;
            while (e < t)
            {
                e += Time.deltaTime;
                float a = e / t;
                inG.alpha = a;
                outG.alpha = 1f - a;
                yield return null;
            }

            inG.alpha = 1;
            outG.alpha = 0;
        }

        void Finish()
        {
            gameObject.SetActive(false);
        }
    }
}
