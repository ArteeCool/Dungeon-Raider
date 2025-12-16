using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

namespace Profile
{
    public class PlayFab : MonoBehaviour
    {
        public static PlayFab Instance { get; private set; }
        
        public event Action<PlayerProfile> ProfileChanged;
        public event Action<String> IdChanged;
        
        public PlayerProfile Profile
        {
            get => _profile;
            set
            {
                _profile = value; 
                ProfileChanged?.Invoke(_profile);
            }
        }
        
        public String PlayerId
        {
            get => _playerId;
            set
            {
                _playerId = value; 
                IdChanged?.Invoke(_playerId);
            }
        }
        
        private String _playerId;
        private PlayerProfile _profile;
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            LogIn();
        }

        private void LogIn()
        {
            PlayFabClientAPI.LoginWithCustomID(new LoginWithCustomIDRequest
            {
                CustomId = $"{(Application.isEditor ? "editor_" : "")}{SystemInfo.deviceUniqueIdentifier}",
                CreateAccount = true,
                InfoRequestParameters = new GetPlayerCombinedInfoRequestParams
                {
                    GetUserData = true,
                    GetUserAccountInfo = true
                }

            }, (result) =>
            {
                if (result.InfoResultPayload.UserData.Count > 0)
                {
                    foreach (KeyValuePair<String, UserDataRecord> variable in result.InfoResultPayload.UserData)
                    {
                        if (result.InfoResultPayload.UserData.ContainsKey(PlayerProfileSaver.Profile))
                        {
                            Profile = JsonConvert.DeserializeObject<PlayerProfile>(variable.Value.Value);
                        }
                    }
                }
                else
                {
                    PlayerProfile profile = new()
                    {
                        Deaths = 0,
                        RoomsCleared = 0,
                        MobsKilled = 0,
                        Username = GenerateUsername()
                    };

                    PlayerProfileSaver.SavePlayerProfile(profile);
                    
                    Profile = profile;
                }
                
                _playerId = result.InfoResultPayload.AccountInfo.PlayFabId;
            }, _ => {});
        }

        private static String GenerateUsername()
        {
            Guid guid = Guid.NewGuid();
            Int64 numeric = BitConverter.ToInt64(guid.ToByteArray(), 0) & 0x7FFFFFFFFFFFFFFF;
            return $"Player#{numeric:D19}";
        }
    }
}