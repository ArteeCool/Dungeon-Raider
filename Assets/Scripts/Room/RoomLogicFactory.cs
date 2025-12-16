using System.Collections.Generic;
using System.Linq;
using Fusion;
using MapGeneration;
using UnityEngine;

namespace Room
{
    public class RoomLogicFactory : NetworkBehaviour
    {
        [SerializeField] private List<RoomPrefab> _roomPrefabs;

        private Dictionary<RoomType, RoomPrefab> _roomLookup;

        public List<NetworkObject> SpawnedRooms { get; private set; } = new();
        
        private void Awake()
        {
            _roomLookup = _roomPrefabs.ToDictionary(x => x.Type, x => x);
        }

        public override void Spawned()
        {
            if (!HasStateAuthority)
                return;

            SceneReferencesHolder.Instance.MapGenerator.MapGenerated += OnMapGenerated;
        }

        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            if (SceneReferencesHolder.Instance != null)
                SceneReferencesHolder.Instance.MapGenerator.MapGenerated -= OnMapGenerated;
        }

        private void OnMapGenerated(List<RoomNode> roomGraph)
        {
            foreach (var room in roomGraph)
                SpawnRoom(room);
        }

        private void SpawnRoom(RoomNode room)
        {
            Vector3 position = new(room.GridPosition.x, room.GridPosition.y, 0);

            if (!_roomLookup.TryGetValue(room.Type, out RoomPrefab roomPrefab)) return;
            
            NetworkObject roomNetworkObject = Runner.Spawn(
                roomPrefab.Prefab, 
                position, 
                Quaternion.identity, 
                onBeforeSpawned: (_, obj) =>
                {
                    obj.GetComponent<BaseRoomController>().SetRoomNode(room);
                }
            );

            SpawnedRooms.Add(roomNetworkObject);
        }
    }
}