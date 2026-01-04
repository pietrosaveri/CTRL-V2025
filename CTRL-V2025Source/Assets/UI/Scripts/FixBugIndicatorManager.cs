using ActionController.Scripts;
using Enemy;
using GameSettings;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Scripts
{
    public class FixBugIndicatorManager : MonoBehaviour
    {
        [SerializeField] private Image enabledImage;
        [SerializeField] private Image disabledImage;

        // Stroke-only radial progress ring
        [SerializeField] private Image progressRing;

        // Component that owns the actual Fix Bug logic
        [SerializeField] private PlayerRemoveBug fixBug;
        
        [SerializeField] private float progressLerpSpeed = 10f;

        private KeyCode fixBugKey;
        
        private float displayedProgress;

        private void Awake()
        {
            fixBugKey = KeyBindingsManager.Instance.GetKey(PlayerAction.FixBug);

            if (!fixBug)
                fixBug = FindFirstObjectByType<PlayerRemoveBug>();
            
            displayedProgress = fixBug.GetProgress();
        }

        private void Update()
        {
            bool isHeld = Input.GetKey(fixBugKey);

            enabledImage.gameObject.SetActive(!isHeld);
            disabledImage.gameObject.SetActive(isHeld);

            float target = fixBug.GetProgress();

            // Snap UP immediately (spam feedback)
            if (target > displayedProgress)
            {
                displayedProgress = target;
            }
            // Smooth DOWN visually
            else
            {
                displayedProgress = Mathf.MoveTowards(
                    displayedProgress,
                    target,
                    Time.deltaTime * 0.5f   // ← THIS is the decay speed
                );
            }

            progressRing.fillAmount = displayedProgress;
        }
    }
}