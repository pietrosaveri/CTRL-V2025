using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameSettings
{
    public enum PlayerAction
    {
        Jump,
        Ctrl,
        CtrlAlternative,
        MoveRight,
        MoveLeft,
        LookUp,
        LookDown,
        Copy,
        Paste,
        Cut,
        Undo,
        FixBug,
        Reset,
    }
    
    public class KeyBindingsManager : MonoBehaviour
    {
        private static KeyBindingsManager _instance;

        public static KeyBindingsManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("KeyBindingsManager");
                    _instance = go.AddComponent<KeyBindingsManager>();
                }
                return _instance;
            }
        }
        
        // A boolean flag indicating whether the CTRL/CMD/SHIFT button is set to TOGGLE MODE
        public bool isCtrlToggle = false;
        
        // A boolean flag indicating whether the UP movement button should trigger JUMP
        public bool jumpWithUp = false;

        // Dictionary to store key bindings
        private readonly Dictionary<PlayerAction, KeyCode> defaultBindings =
#if UNITY_WEBGL
            // Web version's default Key Bindings
            new Dictionary<PlayerAction, KeyCode>()
            {
                { PlayerAction.Jump, KeyCode.Space },
                { PlayerAction.Ctrl, KeyCode.LeftShift },
                { PlayerAction.CtrlAlternative, KeyCode.RightShift },
                { PlayerAction.MoveRight, KeyCode.RightArrow },
                { PlayerAction.MoveLeft, KeyCode.LeftArrow },
                { PlayerAction.LookUp, KeyCode.UpArrow },
                { PlayerAction.LookDown, KeyCode.DownArrow },
                { PlayerAction.Copy, KeyCode.C },
                { PlayerAction.Paste, KeyCode.V },
                { PlayerAction.Cut, KeyCode.X },
                { PlayerAction.Undo, KeyCode.Z },
                { PlayerAction.FixBug, KeyCode.F },
                { PlayerAction.Reset, KeyCode.R }
            };
#else
            // Other versions' default Key Bindings
            new Dictionary<PlayerAction, KeyCode>()
            {
                { PlayerAction.Jump, KeyCode.Space },
                { PlayerAction.Ctrl, KeyCode.LeftControl },
                { PlayerAction.CtrlAlternative, KeyCode.LeftCommand },
                { PlayerAction.MoveRight, KeyCode.RightArrow },
                { PlayerAction.MoveLeft, KeyCode.LeftArrow },
                { PlayerAction.LookUp, KeyCode.UpArrow },
                { PlayerAction.LookDown, KeyCode.DownArrow },
                { PlayerAction.Copy, KeyCode.C },
                { PlayerAction.Paste, KeyCode.V },
                { PlayerAction.Cut, KeyCode.X },
                { PlayerAction.Undo, KeyCode.Z },
                { PlayerAction.FixBug, KeyCode.F },
                { PlayerAction.Reset, KeyCode.R }
            };
#endif


        private Dictionary<PlayerAction, KeyCode> keyBindings;

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);

                // Initialize keyBindings with defaults
                keyBindings = new Dictionary<PlayerAction, KeyCode>(defaultBindings);

                LoadKeyBindings();
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Change a key binding at runtime
        /// </summary>
        public void SetKey(PlayerAction action, KeyCode key)
        {
            if (keyBindings.ContainsKey(action))
            {
                keyBindings[action] = key;
                PlayerPrefs.SetString(action + "Key", key.ToString());
                PlayerPrefs.Save();
            }
            else
            {
                Debug.LogWarning("Unknown action: " + action);
            }
        }

        /// <summary>
        /// Get the KeyCode for an action
        /// </summary>
        public KeyCode GetKey(PlayerAction action)
        {
            if (keyBindings.TryGetValue(action, out KeyCode key))
            {
                return key;
            }

            Debug.LogWarning("Unknown action: " + action);
            return KeyCode.None;
        }

        /// <summary>
        /// Load saved key bindings from PlayerPrefs
        /// </summary>
        private void LoadKeyBindings()
        {
            List<PlayerAction> actions = new List<PlayerAction>(keyBindings.Keys);

            foreach (PlayerAction action in actions)
            {
                string keyString = PlayerPrefs.GetString(action + "Key", keyBindings[action].ToString());
                keyBindings[action] = (KeyCode)Enum.Parse(typeof(KeyCode), keyString);
            }
        }

        /// <summary>
        /// Reset all keys to defaults
        /// </summary>
        public void ResetToDefault()
        {
            keyBindings = new Dictionary<PlayerAction, KeyCode>(defaultBindings);
            foreach (var kvp in keyBindings)
                PlayerPrefs.SetString(kvp.Key + "Key", kvp.Value.ToString());
            PlayerPrefs.Save();
        }
    }
}