using ActionController.Scripts;
using Events_CTRLV;
using GameSettings;
using UnityEngine;

namespace Enemy
{
    /// <summary>
    /// Gestisce la rimozione del bug del player tramite spam input o EventChannel.
    /// </summary>
    public class PlayerRemoveBug : MonoBehaviour
    {
        [Header("Player")]
        [SerializeField] private PlayerAbilities playerAbilities;

        [Header("Bug Settings")]
        [SerializeField] private int clickCount = 50;
        [SerializeField] private float resetTime = 0.5f;
        [SerializeField] private bool isResetInstant = false;
        [SerializeField] private BugAttachedHandler bugHandler;

        [Header("Event Channel (Optional)")]
        [SerializeField] private Events_CTRLV.VoidEventChannelSO removeBugEvent;

        private int counter = 0;
        private float timeCounter = 0f;

        private void OnEnable()
        {
            if (removeBugEvent != null)
                removeBugEvent.OnEventRaised += ForceRemove;
        }

        private void OnDisable()
        {
            if (removeBugEvent != null)
                removeBugEvent.OnEventRaised -= ForceRemove;
        }

        public float GetProgress()
        {
            return (float)counter / clickCount;
        }

        private void Update()
        {
            if (!playerAbilities.enabled)
            {
                HandleInput();
                HandleResetTimer();
            }
        }

        private void HandleInput()
        {
            if (Input.GetKeyDown(KeyBindingsManager.Instance.GetKey(PlayerAction.FixBug)))
            {
                counter++;
                timeCounter = 0f;
                Debug.Log("Click");

                if (counter >= clickCount)
                {
                    Debug.Log("Bug fixed");
                    ResetCounter();
                    /*playerAbilities.enabled = true;
                    bugHandler?.DetachBug();*/
                    removeBugEvent?.RaiseEvent();
                }
            }
        }

        private void HandleResetTimer()
        {
            timeCounter += Time.deltaTime;

            if (timeCounter >= resetTime)
            {
                if (isResetInstant)
                {
                    ResetCounter();
                    Debug.Log("Counter reset");
                }
                else if (counter > 0)
                {
                    counter--;
                    Debug.Log("Counter decreased");
                }

                timeCounter = 0f;
            }
        }

        private void ResetCounter()
        {
            counter = 0;
            timeCounter = 0f;
        }
        
        public void ForceRemove()
        {
            ResetCounter();
            playerAbilities.enabled = true;
            bugHandler?.DetachBug();
            Debug.Log("Bug forcibly reset via EventChannel.");
        }
    }
}
