using UnityEngine;

namespace Events_CTRLV
{
    public class GlitchHandler : MonoBehaviour
    {
        [Header("Effect references")]
        [SerializeField] private RectTransform maskRect; // il Mask che copre lo schermo
        [SerializeField] private float glitchDuration = 10f;
        [SerializeField] private Events_CTRLV.VoidEventChannelSO killPlayerEvent;

        private float glitchTimer = 0f;
        private bool isGlitching = false;

        private Vector3 initialScale;

        private void Awake()
        {
            if(maskRect != null)
                initialScale = maskRect.localScale;
        }

        private void Update()
        {
            if (!isGlitching) return;

            glitchTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(glitchTimer / glitchDuration);

            UpdateGlitchVisual(progress);

            if (progress >= 1f)
            {
                isGlitching = false;
                killPlayerEvent?.RaiseEvent();
            }
        }

        public void StartGlitch()
        {
            if (isGlitching) return;

            glitchTimer = 0f;
            isGlitching = true;

            if(maskRect != null)
                maskRect.gameObject.SetActive(true);

            Debug.Log("Glitch Started");
        }

        public void ResolveGlitch()
        {
            isGlitching = false;
            glitchTimer = 0f;

            if(maskRect != null)
                maskRect.gameObject.SetActive(false);

            Debug.Log("Glitch Resolved");
        }

        private void UpdateGlitchVisual(float progress)
        {
            if(maskRect == null) return;

            // From borders (scale 1) to center (scale 0)
            maskRect.localScale = initialScale * (1f - progress);
        }
    }
}