using System;
using System.Collections;
using UnityEngine;
using LootLocker.Requests;

namespace LootLockerIntegration
{
    /// <summary>
    /// Manages LootLocker authentication and player identity persistence.
    /// Uses guest authentication for Web builds - no email/password required.
    /// Player identity is automatically saved and restored across sessions.
    /// </summary>
    public class LootLockerManager : MonoBehaviour
    {
        private static LootLockerManager _instance;
        public static LootLockerManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("LootLockerManager");
                    _instance = go.AddComponent<LootLockerManager>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        // PlayerPrefs keys for persistent storage
        private const string PLAYER_ID_KEY = "LootLocker_PlayerID";
        private const string PLAYER_NAME_KEY = "LootLocker_PlayerName";
        private const string HAS_REGISTERED_KEY = "LootLocker_HasRegistered";

        // Events for UI updates
        public event Action OnAuthenticationSuccess;
        public event Action<string> OnAuthenticationFailed;
        public event Action OnPlayerNameRequired;
        public event Action<string> OnPlayerNameSet;

        // Player state
        public bool IsAuthenticated { get; private set; }
        public string PlayerID { get; private set; }
        public string PlayerName { get; private set; }
        public bool HasRegisteredName => PlayerPrefs.GetInt(HAS_REGISTERED_KEY, 0) == 1;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Load saved player data
            PlayerID = PlayerPrefs.GetString(PLAYER_ID_KEY, "");
            PlayerName = PlayerPrefs.GetString(PLAYER_NAME_KEY, "");
        }

        private void Start()
        {
            // Automatically start authentication on game start
            StartCoroutine(AuthenticatePlayer());
        }

        /// <summary>
        /// Authenticates the player using LootLocker guest session.
        /// If the player has played before, uses the stored PlayerID to restore their session.
        /// </summary>
        public IEnumerator AuthenticatePlayer()
        {
            bool done = false;
            
            // Use stored PlayerID if available for session persistence
            string storedPlayerID = PlayerPrefs.GetString(PLAYER_ID_KEY, "");
            
            LootLockerSDKManager.StartGuestSession(storedPlayerID, (response) =>
            {
                if (response.success)
                {
                    IsAuthenticated = true;
                    PlayerID = response.player_id.ToString();
                    
                    // Save PlayerID for future sessions
                    PlayerPrefs.SetString(PLAYER_ID_KEY, response.player_identifier);
                    PlayerPrefs.Save();

                    Debug.Log($"[LootLocker] Authentication successful. PlayerID: {PlayerID}");

                    // Check if player needs to set their name
                    if (!HasRegisteredName)
                    {
                        OnPlayerNameRequired?.Invoke();
                    }
                    else
                    {
                        // Restore the player name from local storage
                        PlayerName = PlayerPrefs.GetString(PLAYER_NAME_KEY, "");
                        Debug.Log($"[LootLocker] Restored player name: {PlayerName}");
                    }

                    OnAuthenticationSuccess?.Invoke();
                }
                else
                {
                    IsAuthenticated = false;
                    Debug.LogError($"[LootLocker] Authentication failed: {response.errorData?.message}");
                    OnAuthenticationFailed?.Invoke(response.errorData?.message ?? "Unknown error");
                }
                
                done = true;
            });

            yield return new WaitUntil(() => done);
        }

        /// <summary>
        /// Sets the player's display name. Called only once when the player first plays.
        /// </summary>
        public void SetPlayerName(string name, Action<bool> callback = null)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Debug.LogWarning("[LootLocker] Cannot set empty player name");
                callback?.Invoke(false);
                return;
            }

            // Clean up the name
            name = name.Trim();
            
            // Set the name on LootLocker
            LootLockerSDKManager.SetPlayerName(name, (response) =>
            {
                if (response.success)
                {
                    PlayerName = name;
                    
                    // Save locally for persistence
                    PlayerPrefs.SetString(PLAYER_NAME_KEY, name);
                    PlayerPrefs.SetInt(HAS_REGISTERED_KEY, 1);
                    PlayerPrefs.Save();

                    Debug.Log($"[LootLocker] Player name set to: {name}");
                    OnPlayerNameSet?.Invoke(name);
                    callback?.Invoke(true);
                }
                else
                {
                    Debug.LogError($"[LootLocker] Failed to set player name: {response.errorData?.message}");
                    callback?.Invoke(false);
                }
            });
        }

        /// <summary>
        /// Gets the current player name from LootLocker server.
        /// </summary>
        public void GetPlayerName(Action<string> callback)
        {
            LootLockerSDKManager.GetPlayerName((response) =>
            {
                if (response.success)
                {
                    callback?.Invoke(response.name);
                }
                else
                {
                    Debug.LogError($"[LootLocker] Failed to get player name: {response.errorData?.message}");
                    callback?.Invoke(PlayerName); // Return locally stored name as fallback
                }
            });
        }

        /// <summary>
        /// Checks if the player is ready to play (authenticated and has a name).
        /// </summary>
        public bool IsPlayerReady => IsAuthenticated && HasRegisteredName && !string.IsNullOrEmpty(PlayerName);

        /// <summary>
        /// Clears all player data (for debugging/testing purposes).
        /// </summary>
        [ContextMenu("Clear Player Data")]
        public void ClearPlayerData()
        {
            PlayerPrefs.DeleteKey(PLAYER_ID_KEY);
            PlayerPrefs.DeleteKey(PLAYER_NAME_KEY);
            PlayerPrefs.DeleteKey(HAS_REGISTERED_KEY);
            PlayerPrefs.Save();
            
            PlayerID = "";
            PlayerName = "";
            IsAuthenticated = false;
            
            Debug.Log("[LootLocker] Player data cleared");
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
    }
}
