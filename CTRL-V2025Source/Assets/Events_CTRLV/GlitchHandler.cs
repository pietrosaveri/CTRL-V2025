using UnityEngine;

namespace Events_CTRLV
{
    public class GlitchHandler : MonoBehaviour
    {
        [Header("Effect references")]
        [SerializeField] private Material glitchMaterial; // Materiale con GlitchEffectShader
        [SerializeField] private float glitchDuration = 2f; // durata dell'effetto
        [SerializeField] private VoidEventChannelSO killPlayerEvent;

        private float glitchTimer = 0f;
        private bool isGlitching = false;

        private float maxRadius = 1; // distanza massima dal centro agli angoli (0.5*sqrt(2))

        private void Start()
        {
            if (glitchMaterial != null)
                glitchMaterial.SetFloat("_Progress", 0f);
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
            
            int player = LayerMask.NameToLayer("Player");
            int deadPixelLayer = LayerMask.NameToLayer("EnemyDeadPixel");

            // Disattiva collider Player <-> DeadPixel
            Physics2D.IgnoreLayerCollision(player, deadPixelLayer, true);

            if (glitchMaterial != null)
                glitchMaterial.SetFloat("_Progress", 0f);

            Debug.Log("Glitch Started");
        }

        private void UpdateGlitchVisual(float progress)
        {
            if (glitchMaterial == null) return;

            // Calcola il radius in base al progresso (da 0 a maxRadius)
            float radius = Mathf.Lerp(0f, maxRadius, progress);
            glitchMaterial.SetFloat("_Progress", radius);
        }

        public void ResolveGlitch()
        {
            isGlitching = false;
            glitchTimer = 0f;
            
            int player = LayerMask.NameToLayer("Player");
            int deadPixelLayer = LayerMask.NameToLayer("EnemyDeadPixel");

            // Riattiva collider Player <-> DeadPixel
            Physics2D.IgnoreLayerCollision(player, deadPixelLayer, false);

            if (glitchMaterial != null)
                glitchMaterial.SetFloat("_Progress", 0f);

            Debug.Log("Glitch Reset");
        }
    }
}