using System;
using Fusion;
using UnityEngine;

namespace MapGeneration.Placers
{
    public class DoorsPlacer : NetworkBehaviour
    {
        private MapRenderer _mapRenderer;
        
        private void Awake()
        {
            _mapRenderer = GetComponent<MapRenderer>();
        }
        
        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        public void RPC_PlaceDoors(Int32 roomId)
        {
            RoomNode roomNode = SceneReferencesHolder.Instance.MapGenerator.SpawnedRooms[roomId];
            
            Vector2Int myCenter = roomNode.GridPosition + new Vector2Int(roomNode.RoomSize / 2, roomNode.RoomSize / 2);

            Boolean hasConnectionNorth = false;
            Boolean hasConnectionSouth = false;
            Boolean hasConnectionEast = false;
            Boolean hasConnectionWest = false;

            foreach (RoomNode neighbor in roomNode.Connections)
            {
                Vector2Int neighborCenter = neighbor.GridPosition + new Vector2Int(neighbor.RoomSize / 2, neighbor.RoomSize / 2);
        
                Vector2Int direction = neighborCenter - myCenter;

                if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
                {
                    if (direction.x > 0)
                        hasConnectionEast = true;
                    else
                        hasConnectionWest = true;
                }
                else
                {
                    if (direction.y > 0)
                        hasConnectionNorth = true;
                    else
                        hasConnectionSouth = true;
                }
            }
            
            Int32 centerOffset = roomNode.RoomSize / 2; 
    
            Int32 pos1 = centerOffset - 1; 
            Int32 pos2 = centerOffset;
            
            if (hasConnectionNorth)
            {
                Int32 yPos = roomNode.GridPosition.y + roomNode.RoomSize - 1;
        
                _mapRenderer.PaintTile(new Vector3Int(roomNode.GridPosition.x + pos1, yPos, 0), TileTypes.DoorTopLeft, false);
                _mapRenderer.PaintTile(new Vector3Int(roomNode.GridPosition.x + pos2, yPos, 0), TileTypes.DoorTopRight, false);
            }

            if (hasConnectionSouth)
            {
                Int32 yPos = roomNode.GridPosition.y;

                _mapRenderer.PaintTile(new Vector3Int(roomNode.GridPosition.x + pos1, yPos, 0), TileTypes.DoorTopLeft, false);
                _mapRenderer.PaintTile(new Vector3Int(roomNode.GridPosition.x + pos2, yPos, 0), TileTypes.DoorTopRight, false);
            }

            if (hasConnectionWest)
            {
                Int32 xPos = roomNode.GridPosition.x;

                _mapRenderer.PaintTile(new Vector3Int(xPos, roomNode.GridPosition.y + pos1, 0), TileTypes.DoorSideLeft, false);
                _mapRenderer.PaintTile(new Vector3Int(xPos, roomNode.GridPosition.y + pos2, 0), TileTypes.DoorSideRight, false);
            }

            if (hasConnectionEast)
            {
                Int32 xPos = roomNode.GridPosition.x + roomNode.RoomSize - 1;

                _mapRenderer.PaintTile(new Vector3Int(xPos, roomNode.GridPosition.y + pos1, 0), TileTypes.DoorSideLeft, true);
                _mapRenderer.PaintTile(new Vector3Int(xPos, roomNode.GridPosition.y + pos2, 0), TileTypes.DoorSideRight, true);
            }
        }
    }
}