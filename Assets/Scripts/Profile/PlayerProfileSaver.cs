using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.DataModels;
using EntityKey = PlayFab.DataModels.EntityKey;

namespace Profile
{
    public static class PlayerProfileSaver
    {
        public const String Profile = "Profile";

        public static void SavePlayerProfile(PlayerProfile profile, Action<Boolean> callback)
        {
            String serializedProfile = JsonConvert.SerializeObject(profile);
            Dictionary<String, String> data = new() { [Profile] = serializedProfile };

            PlayFabClientAPI.UpdateUserData(new UpdateUserDataRequest
                {
                    Data = data
                },
                _ => callback?.Invoke(true),
                _ => callback?.Invoke(false));
        }        
        
        public static void SavePlayerProfile(PlayerProfile profile)
        {
            String serializedProfile = JsonConvert.SerializeObject(profile);
            Dictionary<String, String> data = new() { [Profile] = serializedProfile };

            PlayFabClientAPI.UpdateUserData(new UpdateUserDataRequest
                {
                    Data = data
                },
                _ => {},  
                _ => {}
            );
        }
        
        public static void SaveAvatar(String filePath, String playerId)
        {
            PlayFabDataAPI.InitiateFileUploads(new InitiateFileUploadsRequest
            {
                Entity = new EntityKey
                {
                    Id = playerId,
                    Type = "title_player_account"
                },
                FileNames = new List<String> { "avatar" }
            }, _ => {}, _ => { });
        }
    }
}