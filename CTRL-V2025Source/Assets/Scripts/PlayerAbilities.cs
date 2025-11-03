using UnityEngine;

namespace TarodevController
{
    /// <summary>
    /// This script is dedicated to receiving and handling the inputs for the CTRL Abilities
    /// </summary>
    
    [RequireComponent(typeof(PlayerController))]
    public class PlayerAbilities : MonoBehaviour
    {
        public KeyCode ctrlKey = KeyCode.LeftControl;
        public KeyCode cmdLKey = KeyCode.LeftCommand;
        
        public KeyCode copyKey = KeyCode.C;
        public KeyCode pasteKey = KeyCode.V;
        public KeyCode cutKey = KeyCode.X;
        public KeyCode undoKey = KeyCode.Z;
        
        // Checks which input is firing in this frame
        private void Update()
        {
            // A Bool value specifying whether the CTRL button is being pressed.
            // Requires a prolonged press.
            bool ctrlHeld = Input.GetKey(ctrlKey) || Input.GetKey(cmdLKey);
            
            // A Bool value specifying whether the Copy button (C) is being pressed
            bool copy = Input.GetKeyDown(copyKey);
            // A Bool value specifying whether the Paste button (V) is being pressed
            bool paste = Input.GetKeyDown(pasteKey);
            // A Bool value specifying whether the Cut button (X) is being pressed
            bool cut = Input.GetKeyDown(cutKey);
            // A Bool value specifying whether the Undo button (Z) is being pressed
            bool undo = Input.GetKeyDown(undoKey);

            // Checks if CTRL is being pressed.
            // All input require a combination of CTRL + 2nd key.
            if (ctrlHeld)
            {
                // CTRL is pressed
                // TODO: Implement hint overlay for Abilities targets
                
                // Check if any 2nd key is also pressed
                if (copy) Copy();
                else if (paste) Paste();
                else if (cut) Cut();
                else if (undo) Undo();
            }
        }
        
        // A function that handles the Copy Ability (CTRL-C)
        private void Copy()
        {
            print("Copied!");
            // TODO: Implement copy
        }
        
        // A function that handles the Paste Ability (CTRL-V)
        private void Paste()
        {
            print("Pasted!");
            // TODO: Implement paste
        }
        
        // A function that handles the Cut Ability (CTRL-X)
        private void Cut()
        {
            print("Cut!");
            // TODO: Implement cut
        }
        
        // A function that handles the Undo Ability (CTRL-Z)
        private void Undo()
        {
            print("Undone!");
            // TODO: Implement undo
        }
    }
}