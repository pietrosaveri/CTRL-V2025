using System;
using UnityEngine;

namespace UI.Scripts
{
    public class TriggerPauseBtn : MonoBehaviour
    {
        [SerializeField] private PauseManager pauseManager;

        private void Start()
        {
            if (!pauseManager)
                pauseManager = FindFirstObjectByType<PauseManager>();
        }

        public void TriggerPause()
        {
            pauseManager.Pause();
        }
    }
}
