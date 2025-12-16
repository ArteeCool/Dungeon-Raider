using System;
using Fusion;
using UnityEngine;

namespace Room
{
    public class NormalRoomController : BaseRoomController
    {
        protected override void OnPlayerEntered(Transform player)
        {
            SceneReferencesHolder.Instance.DoorsPlacer.RPC_PlaceDoors(RoomNode.Id);

            foreach ((PlayerRef _, Transform playerTransform) in PlayerTransforms)
            {
                if (playerTransform == player) continue;

                playerTransform.position = player.position;
            }

            if (PlayersInside.Count == 1)
                SpawnMobs();
        }

        protected override void OnPlayerExited(Transform player)
        {
            if (PlayersInside.Count == 0)
                OpenDoors();
        }

        private void SpawnMobs()
        {
            Int32 mobCount = RoomNode.RoomSize / 2;
            
        }

        private void OpenDoors()
        {
        }
    }
}