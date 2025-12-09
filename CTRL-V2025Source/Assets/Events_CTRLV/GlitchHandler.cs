using UnityEngine;

namespace Events_CTRLV
{
    public class GlitchHandler : MonoBehaviour
    {
        [Header("Riferimenti agli effetti")]
        [SerializeField] private GameObject screenGlitchEffect;
        [SerializeField] private float glitchDuration = 10f; // Time before death (glitching)
        [SerializeField] private Events_CTRLV.VoidEventChannelSO killPlayerEvent; // Death event for the player

        private float glitchTimer = 0f;
        private bool isGlitching = false;

        private void Update()
        {
            if (!isGlitching) return;

            glitchTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(glitchTimer / glitchDuration);

            UpdateGlitchVisual(progress);

            // Trigger death when glitching comes to max
            if (progress >= 1f)
            {
                isGlitching = false;
                killPlayerEvent?.RaiseEvent();
            }
        }

        // Start glitching
        public void StartGlitch()
        {
            if (isGlitching) return;

            glitchTimer = 0f;
            isGlitching = true;

            if (screenGlitchEffect) screenGlitchEffect.SetActive(true);
            Debug.Log("Glitch Started");
        }

        // End glitching
        public void ResolveGlitch()
        {
            isGlitching = false;
            glitchTimer = 0f;

            if (screenGlitchEffect) screenGlitchEffect.SetActive(false);
            Debug.Log("Glitch Resolved");
        }

        // Aggiorna l'effetto visivo in base alla progressione (0 = nulla, 1 = schermo coperto)
        private void UpdateGlitchVisual(float progress)
        {
            if (screenGlitchEffect == null) return;

            // Questo è un esempio semplice: scala il canvas/immagine del glitch
            screenGlitchEffect.transform.localScale = Vector3.one * progress;

            // Se vuoi un shader, puoi passare progress come parametro
            // screenGlitchEffect.GetComponent<Renderer>().material.SetFloat("_GlitchAmount", progress);
        }
    }
}
