using ActionController.Scripts;
using Events;
using UnityEngine;

namespace Enemy
{
    public class PlayerRemoveBug : MonoBehaviour
    {
        [SerializeField] private PlayerAbilities playerAbilities;
        
        [SerializeField] private int clickCount = 50;
        
        [SerializeField] private float resetTime = 0.5f;
        
        [SerializeField] private KeyCode spamButton = KeyCode.F;
        
        [SerializeField] private bool isResetInstant =  false;
        
        [SerializeField] private BugAttachedHandler bugHandler; // To remove the attached bug

        private int counter = 0;
        private float timeCounter = 0f;

        /// <summary>
        /// Returns a float value between 0 and 1 indicating the progress of the spam (current counter / total clicks) 
        /// </summary>
        public float GetProgress()
        {
            return (float)counter / (float)clickCount;
        }

        // Update is called once per frame
        void Update()
        {
            if (!playerAbilities.enabled)
            {
                if (Input.GetKeyDown(spamButton))
                {
                    // Player has clicked the button, count the click but don't increase the time
                    counter++;
                    
                    print("Click");
                    
                    // Reset the pause time counter
                    timeCounter = 0;
                    
                    // Check if player has spammed enough
                    if (counter >= clickCount)
                    {
                        print("Bug fixed");
                        Reset();
                        // Re-enable Abilities
                        playerAbilities.enabled = true;
                        // Detach bug
                        if (bugHandler != null)
                            bugHandler.DetachBug();
                    }
                }
                else
                {
                    // Player has NOT clicked the button, add the deltaTime into the timeCounter to check
                    // if the player has stopped spamming
                    timeCounter += Time.deltaTime;
                    
                    // If the wait between clicks is too much, reset the counter -> Player loses its spam progress
                    if (timeCounter >= resetTime)
                    {
                        if (isResetInstant)
                        {
                            Reset();
                            print("Counter reset");
                        }
                        else
                        {
                            if (counter > 0)
                            {
                                counter--;
                                print("Counter decreased");
                            }
                        }
                    }
                }
            }
        }

        private void Reset()
        {
            counter = 0;
            timeCounter = 0f;
        }
    }
}
