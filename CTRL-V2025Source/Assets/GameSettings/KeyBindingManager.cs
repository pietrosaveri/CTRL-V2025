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
        ShowMap,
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
                    var go = new GameObject(nameof(KeyBindingsManager));
                    _instance = go.AddComponent<KeyBindingsManager>();
                }

                return _instance;
            }
        }

        /* =======================
         *  SETTINGS (PERSISTENT)
         * ======================= */

        public bool isCtrlToggle { get; private set; }
        public bool jumpWithUp { get; private set; }
        public bool useRealisticGameOverScreen { get; private set; }

        public bool isShiftSetAsMeta { get; private set; }
        public MovementPresets currentMovementPreset { get; private set; }

        /* =======================
         *  KEY BINDINGS
         * ======================= */

#if UNITY_WEBGL
        private readonly Dictionary<PlayerAction, KeyCode> defaultBindings = new()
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
            { PlayerAction.Reset, KeyCode.R },
            { PlayerAction.ShowMap, KeyCode.M }
        };
#else
        private readonly Dictionary<PlayerAction, KeyCode> defaultBindings = new()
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
            { PlayerAction.Reset, KeyCode.R },
            { PlayerAction.ShowMap, KeyCode.M }
        };
#endif

        private Dictionary<PlayerAction, KeyCode> keyBindings;

        /* =======================
         *  UNITY LIFECYCLE
         * ======================= */

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            keyBindings = new Dictionary<PlayerAction, KeyCode>(defaultBindings);

            LoadAll();
        }

        /* =======================
         *  PUBLIC API
         * ======================= */

        public KeyCode GetKey(PlayerAction action) =>
            keyBindings.TryGetValue(action, out var key) ? key : KeyCode.None;

        public void SetKey(PlayerAction action, KeyCode key)
        {
            keyBindings[action] = key;
            SaveKey(action);
        }

        public void SetMovementMode(MovementPresets preset)
        {
            currentMovementPreset = preset;

            switch (preset)
            {
                case MovementPresets.WASD:
                    ApplyMovement(KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D);
                    break;
                case MovementPresets.IJKL:
                    ApplyMovement(KeyCode.I, KeyCode.J, KeyCode.K, KeyCode.L);
                    break;
                case MovementPresets.arrows:
                    ApplyMovement(KeyCode.UpArrow, KeyCode.LeftArrow, KeyCode.DownArrow, KeyCode.RightArrow);
                    break;
            }

            SaveSettings();
            SaveAllKeys();
        }

        public void SetShiftAsMetaButton()
        {
            keyBindings[PlayerAction.Ctrl] = KeyCode.LeftShift;
            keyBindings[PlayerAction.CtrlAlternative] = KeyCode.RightShift;
            isShiftSetAsMeta = true;

            SaveSettings();
            SaveAllKeys();
        }

        public void SetCtrlCmdAsMetaButton()
        {
            keyBindings[PlayerAction.Ctrl] = KeyCode.LeftControl;
            keyBindings[PlayerAction.CtrlAlternative] = KeyCode.LeftCommand;
            isShiftSetAsMeta = false;

            SaveSettings();
            SaveAllKeys();
        }

        public void SetJumpWithUp(bool value)
        {
            jumpWithUp = value;
            SaveSettings();
        }

        public void SetCtrlToggle(bool value)
        {
            isCtrlToggle = value;
            SaveSettings();
        }

        public void SetRealisticGameOver(bool value)
        {
            useRealisticGameOverScreen = value;
            SaveSettings();
        }

        public void ResetToDefaults()
        {
            keyBindings = new Dictionary<PlayerAction, KeyCode>(defaultBindings);

            isCtrlToggle = false;
            jumpWithUp = false;
            useRealisticGameOverScreen = false;

#if UNITY_WEBGL
            isShiftSetAsMeta = true;
#else
            isShiftSetAsMeta = false;
#endif

            currentMovementPreset = MovementPresets.arrows;

            SaveAll();
        }

        /* =======================
         *  SAVE / LOAD
         * ======================= */

        private void LoadAll()
        {
            // Keys
            foreach (var action in defaultBindings.Keys)
            {
                var keyString = PlayerPrefs.GetString(KeyPref(action), defaultBindings[action].ToString());
                keyBindings[action] = Enum.Parse<KeyCode>(keyString);
            }

            // Settings
            isCtrlToggle = PlayerPrefs.GetInt("CtrlToggle", 0) == 1;
            jumpWithUp = PlayerPrefs.GetInt("JumpWithUp", 0) == 1;
            useRealisticGameOverScreen = PlayerPrefs.GetInt("RealisticGameOver", 0) == 1;
            isShiftSetAsMeta = PlayerPrefs.GetInt("ShiftAsMeta", 0) == 1;

            currentMovementPreset = (MovementPresets)
                PlayerPrefs.GetInt("MovementPreset", (int)MovementPresets.arrows);

            if (GetKey(PlayerAction.Ctrl) == KeyCode.LeftControl)
                isShiftSetAsMeta = false;
            else if (GetKey(PlayerAction.Ctrl) == KeyCode.LeftShift)
                isShiftSetAsMeta = true;

            switch (GetKey(PlayerAction.LookUp))
            {
                case KeyCode.W: currentMovementPreset = MovementPresets.WASD; break;
                case KeyCode.I: currentMovementPreset = MovementPresets.IJKL; break;
                case KeyCode.UpArrow: currentMovementPreset = MovementPresets.arrows; break;
            }
        }

        private void SaveAll()
        {
            SaveSettings();
            SaveAllKeys();
            PlayerPrefs.Save();
        }

        private void SaveSettings()
        {
            PlayerPrefs.SetInt("CtrlToggle", isCtrlToggle ? 1 : 0);
            PlayerPrefs.SetInt("JumpWithUp", jumpWithUp ? 1 : 0);
            PlayerPrefs.SetInt("RealisticGameOver", useRealisticGameOverScreen ? 1 : 0);
            PlayerPrefs.SetInt("ShiftAsMeta", isShiftSetAsMeta ? 1 : 0);
            PlayerPrefs.SetInt("MovementPreset", (int)currentMovementPreset);
        }

        private void SaveKey(PlayerAction action) =>
            PlayerPrefs.SetString(KeyPref(action), keyBindings[action].ToString());

        private void SaveAllKeys()
        {
            foreach (var kv in keyBindings)
                SaveKey(kv.Key);
        }

        private static string KeyPref(PlayerAction action) => $"Key_{action}";

        /* =======================
         *  HELPERS
         * ======================= */

        private void ApplyMovement(KeyCode up, KeyCode left, KeyCode down, KeyCode right)
        {
            keyBindings[PlayerAction.LookUp] = up;
            keyBindings[PlayerAction.MoveLeft] = left;
            keyBindings[PlayerAction.LookDown] = down;
            keyBindings[PlayerAction.MoveRight] = right;
        }

        public enum MovementPresets
        {
            WASD,
            IJKL,
            arrows
        }

        private static PlayerAction? ConvertToAction(String actionName)
        {
            switch (actionName)
            {
                case "CTRL": return PlayerAction.Ctrl;
                case "CTRL_ALT": return PlayerAction.CtrlAlternative;
                case "LOOK_UP": return PlayerAction.LookUp;
                case "LOOK_DOWN": return PlayerAction.LookDown;
                case "MOVE_RIGHT": return PlayerAction.MoveRight;
                case "MOVE_LEFT": return PlayerAction.MoveLeft;
                case "JUMP": return PlayerAction.Jump;
                case "COPY": return PlayerAction.Copy;
                case "PASTE": return PlayerAction.Paste;
                case "CUT": return PlayerAction.Cut;
                case "UNDO": return PlayerAction.Undo;
                case "SHOW_MAP": return PlayerAction.ShowMap;
                case "FIX_BUG": return PlayerAction.FixBug;
                default: return null;
            }
        }
        
        public String GetKeySpriteName(String actionString)
        {
            var keycode = !string.IsNullOrEmpty(actionString)
                ? (ConvertToAction(actionString) is { } action && Instance.keyBindings != null && Instance.keyBindings.TryGetValue(action, out var k) ? k : KeyCode.None)
                : KeyCode.None;
            var name = "";

            switch (keycode)
            {
                case KeyCode.LeftControl: name = "ctrl"; break;
                case KeyCode.LeftCommand: name = "command"; break;
                case KeyCode.LeftShift or KeyCode.RightShift: name = "shift"; break;
                case KeyCode.Tab: name = "tab"; break;
                case KeyCode.Space: name = "space"; break;
                case KeyCode.W: name = "w"; break;
                case KeyCode.A: name = "a"; break;
                case  KeyCode.S: name = "s"; break;
                case KeyCode.D: name = "d"; break;
                case KeyCode.I: name = "i"; break;
                case KeyCode.J: name = "j"; break;
                case KeyCode.K: name = "k"; break;
                case KeyCode.L: name = "l"; break;
                case KeyCode.UpArrow: name = "arrow_up"; break;
                case KeyCode.DownArrow: name = "arrow_down"; break;
                case KeyCode.LeftArrow: name = "arrow_left"; break;
                case KeyCode.RightArrow: name = "arrow_right"; break;
                case KeyCode.F: name = "f"; break;
                case KeyCode.M: name = "m"; break;
                case KeyCode.C: name = "c"; break;
                case KeyCode.V: name = "v"; break;
                case KeyCode.X: name = "x"; break;
                case KeyCode.Z: name = "z"; break;
                default: name = "unknown"; break;
            }

            return "keyboard_" + name + "_0";
        }
    }
}