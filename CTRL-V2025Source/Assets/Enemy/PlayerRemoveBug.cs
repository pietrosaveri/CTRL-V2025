using ActionController.Scripts;
using Events_CTRLV;
using GameManagement.Audio;
using GameSettings;
using UnityEngine;

namespace Enemy
{
    public class PlayerRemoveBug : MonoBehaviour
    {
        [Header("Bug Settings")]
        [SerializeField] private int clickCount = 50;
        [SerializeField] private float resetTime = 0.5f;
        [SerializeField] private bool isResetInstant = false;

        [Header("Event")]
        [SerializeField] private Events_CTRLV.GameObjectEventChannelSO onBugRemoved;

        private int counter = 0;
        private float timeCounter = 0f;
        private GameObject currentBug;

        public float GetProgress() => (float)counter / clickCount;

        private void Update()
        {
            HandleInput();
            HandleResetTimer();
        }
        
        public void SetCurrentBug(GameObject bug)
        {
            currentBug = bug;
        }

        private void HandleInput()
        {
            if (Input.GetKeyDown(KeyBindingsManager.Instance.GetKey(PlayerAction.FixBug)))
            {
                counter++;
                timeCounter = 0f;

                if (counter >= clickCount)
                {
                    AudioManager.Instance.PlayFromEvent(AudioClipEnum.FixBug);
                    ResetCounter();
                    onBugRemoved?.RaiseEvent(currentBug);
                }
            }
        }

        private void HandleResetTimer()
        {
            timeCounter += Time.deltaTime;

            if (timeCounter >= resetTime)
            {
                if (isResetInstant)
                    ResetCounter();
                else if (counter > 0)
                    counter--;

                timeCounter = 0f;
            }
        }

        private void ResetCounter()
        {
            counter = 0;
            timeCounter = 0f;
        }
    }
}