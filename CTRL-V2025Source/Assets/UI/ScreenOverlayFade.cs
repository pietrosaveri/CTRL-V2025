using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScreenOverlayFade : MonoBehaviour
{
    public Image overlayImage;
    public float fadeDuration = 0.25f;

    private Coroutine fadeRoutine;

    [Tooltip("The Opacity of the overlay when it is shown")]
    [SerializeField] private float enabledOpacity = 0.5f;
    [Tooltip("The Opacity of the overlay when it is hidden")]
    [SerializeField] private float disabledOpacity = 0f;

    public void FadeIn() => StartFade(enabledOpacity);
    public void FadeOut() => StartFade(disabledOpacity);

    private void StartFade(float targetAlpha)
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(Fade(targetAlpha));
    }

    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = overlayImage.color.a;
        float time = 0;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float t = time / fadeDuration;
            Color c = overlayImage.color;
            c.a = Mathf.Lerp(startAlpha, targetAlpha, t);
            overlayImage.color = c;
            yield return null;
        }
    }
}