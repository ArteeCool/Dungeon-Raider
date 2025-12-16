using System;
using System.Collections.Generic;
using Fusion;
using UnityEngine;
using MapGeneration;
using Player;
using Room;

namespace Networking
{
    public class PlayerDeployer : SimulationBehaviour, IPlayerJoined, IPlayerLeft, ISceneLoadDone
    {
        [SerializeField] private GameObject _playerPrefab;

        public Dictionary<PlayerRef, NetworkObject> SpawnedCharacters { get; private set; } = new();
        
        private readonly HashSet<PlayerRef> _pendingPlayers = new();

        public void SceneLoadDone(in SceneLoadDoneArgs sceneInfo)
        {
            if (Runner.IsServer)
            {
                InitializeMapGenerator();
            }
        }

        public void InitializeMapGenerator()
        {
            if (SceneReferencesHolder.Instance != null && SceneReferencesHolder.Instance.MapGenerator != null)
            {
                SceneReferencesHolder.Instance.MapGenerator.MapGenerated -= OnMapGenerated;
                SceneReferencesHolder.Instance.MapGenerator.MapGenerated += OnMapGenerated;
            }
        }
        
        public void OnDisable()
        {
            if (SceneReferencesHolder.Instance != null && SceneReferencesHolder.Instance.MapGenerator != null)
            {
                SceneReferencesHolder.Instance.MapGenerator.MapGenerated -= OnMapGenerated;
            }
        }

        public void PlayerJoined(PlayerRef player)
        {
            if (!Runner.IsServer) return;

            if (IsMapReady())
            {
                SpawnPlayer(player, SceneReferencesHolder.Instance.MapGenerator);
            }
            else
            {
                _pendingPlayers.Add(player);
            }
        }

        public void PlayerLeft(PlayerRef player)
        {
            if (_pendingPlayers.Contains(player))
            {
                _pendingPlayers.Remove(player);
            }

            if (SpawnedCharacters.TryGetValue(player, out NetworkObject obj))
            {
                Runner.Despawn(obj);
                SpawnedCharacters.Remove(player);
            }
        }

        private void OnMapGenerated(List<RoomNode> roomGraph)
        {
            foreach (var player in _pendingPlayers)
            {
                SpawnPlayer(player, SceneReferencesHolder.Instance.MapGenerator);
            }
            
            _pendingPlayers.Clear();
        }

        private void SpawnPlayer(PlayerRef player, MapGenerator mapGenerator)
        {
            if (mapGenerator.SpawnedRooms.Count == 0) return;

            RoomNode startRoom = mapGenerator.SpawnedRooms[0];
            Vector3 spawnPosition = startRoom.GridPosition + new Vector2(startRoom.RoomSize / 2f, startRoom.RoomSize / 2f);

            NetworkObject playerObj = Runner.Spawn(_playerPrefab, spawnPosition, Quaternion.identity, player);
            SpawnedCharacters.Add(player, playerObj);
            
            List<NetworkObject> rooms = SceneReferencesHolder.Instance.RoomLogicFactory.SpawnedRooms;

            foreach (NetworkObject room in rooms)
            {
                room.GetComponent<BaseRoomController>().SetPlayerTransform(player, playerObj.transform);
            }
        }

        private static Boolean IsMapReady()
        {
            return SceneReferencesHolder.Instance != null &&
                   SceneReferencesHolder.Instance.MapGenerator != null &&
                   SceneReferencesHolder.Instance.MapGenerator.SpawnedRooms.Count > 0;
        }
    }
}