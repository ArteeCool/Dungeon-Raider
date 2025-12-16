using System;
using System.Collections.Generic;
using Fusion;
using MapGeneration;
using Networking;
using Player;
using UnityEngine;

namespace Room
{
    public abstract class BaseRoomController : NetworkBehaviour
    {
        protected RoomNode RoomNode;
        protected readonly HashSet<PlayerRef> PlayersInside = new();
        protected HashSet<Vector2Int> CachedPositions;

        private RoomNode _pendingNode;
        protected readonly Dictionary<PlayerRef, Transform> PlayerTransforms = new();
        
        public override void Spawned()
        {
            RoomNode = _pendingNode;
            GenerateGridPositions();
        }
        
        public void SetRoomNode(RoomNode node)
        {
            _pendingNode = node;
        }
        
        public void SetPlayerTransform(PlayerRef player, Transform playerTransform)
        {
            PlayerTransforms[player] = playerTransform;
        }

        private void GenerateGridPositions()
        {
            Int32 size = RoomNode.RoomSize;
            CachedPositions = new HashSet<Vector2Int>();

            for (Int32 x = 1; x < size - 1; x++)
            for (Int32 y = 1; y < size - 1; y++)
                CachedPositions.Add(
                    new Vector2Int(x, y) + RoomNode.GridPosition
                );
        }

        public override void FixedUpdateNetwork()
        {
            if (!HasStateAuthority || CachedPositions == null)
                return;

            foreach ((PlayerRef playerRef, Transform playerObject) in PlayerTransforms)
            {
                Boolean inside = IsInside(playerObject.transform.position);

                if (inside && PlayersInside.Add(playerRef))
                    OnPlayerEntered(playerObject);

                else if (!inside && PlayersInside.Remove(playerRef))
                    OnPlayerExited(playerObject);
            }
        }

        private Boolean IsInside(Vector3 worldPos)
        {
            Vector2Int grid = new(
                Mathf.FloorToInt(worldPos.x),
                Mathf.FloorToInt(worldPos.y)
            );

            return CachedPositions.Contains(grid);
        }

        protected abstract void OnPlayerEntered(Transform player);
        protected abstract void OnPlayerExited(Transform player);
    }
}
