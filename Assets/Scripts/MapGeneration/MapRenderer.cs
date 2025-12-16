    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Tilemaps;
    using Random = System.Random;

    namespace MapGeneration
    {
        public class MapRenderer : MonoBehaviour
        {
            [Header("References")] 
            [SerializeField] private Tilemap _floorTilemap;
            [SerializeField] private Tilemap _wallsTilemap;
            [SerializeField] private Tilemap _decorationTilemap;
            
            [Header("Assets")] 
            [SerializeField] private List<TileList> _tiles;

            [Header("Settings")]
            [SerializeField] private Int32 _torchSpawnChance;
            
            private readonly List<(Vector3Int pos, TileTypes type)> _wallTiles = new();
            private Dictionary<TileTypes, List<TileBase>> _tileLookup;
            private Random _rng;
            
            public void Render(List<RoomNode> graph, Random rng)
            {
                _rng = rng;

                InitializeTileLookup();
                _wallsTilemap.ClearAllTiles();
                _floorTilemap.ClearAllTiles();

                foreach (RoomNode room in graph) DrawRoom(room);

                DrawCorridors(graph);

                DrawTorches(graph);
            }

            private void InitializeTileLookup()
            {
                _tileLookup = new Dictionary<TileTypes, List<TileBase>>();
                foreach (TileList t in _tiles)
                {
                    List<TileBase> baseList = new();
                    foreach (Tile tile in t.Prefabs) baseList.Add(tile);
                    _tileLookup.Add(t.Type, baseList);
                }
            }

            private void DrawRoom(RoomNode room)
            {
                for (Int32 x = 0; x < room.RoomSize; x++)
                for (Int32 y = 0; y < room.RoomSize; y++)
                {
                    Vector3Int pos = new(room.GridPosition.x + x, room.GridPosition.y + y, 0);
                    TileTypes type = GetRoomTileType(room, x, y);
                    PaintTile(pos, type, false);
                }
            }

            private TileTypes GetRoomTileType(RoomNode room, Int32 x, Int32 y)
            {
                if (x == 0) return y == 0 ? TileTypes.CornerLeft : TileTypes.WallLeft;
                if (x == room.RoomSize - 1) return y == 0 ? TileTypes.CornerRight : TileTypes.WallRight;
                if (y == 0) return TileTypes.WallBottom;
                return y == room.RoomSize - 1 ? TileTypes.WallTop : TileTypes.Floor;
            }

            private void DrawCorridors(List<RoomNode> graph)
            {
                HashSet<(RoomNode, RoomNode)> drawn = new();

                foreach (RoomNode room in graph)
                foreach (RoomNode neighbor in room.Connections)
                {
                    if (drawn.Contains((neighbor, room))) continue;

                    CalculateAndDrawCorridor(room, neighbor);
                    drawn.Add((room, neighbor));
                }
            }

            private void CalculateAndDrawCorridor(RoomNode roomA, RoomNode roomB)
            {
                Vector2Int centerA = roomA.GridPosition + new Vector2Int(roomA.RoomSize / 2, roomA.RoomSize / 2);
                Vector2Int centerB = roomB.GridPosition + new Vector2Int(roomB.RoomSize / 2, roomB.RoomSize / 2);
                Vector2Int dir = centerB - centerA;

                if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
                    DrawHorizontalCorridor(roomA, roomB, dir.x > 0);
                else
                    DrawVerticalCorridor(roomA, roomB, dir.y > 0);
            }

            private Tilemap GetTilemapForType(TileTypes type)
            {
                return type switch
                {
                    TileTypes.Floor => _floorTilemap,
                    
                    TileTypes.WallLeft
                        or TileTypes.WallRight
                        or TileTypes.WallTop
                        or TileTypes.WallBottom
                        or TileTypes.CornerLeft
                        or TileTypes.CornerRight
                        or TileTypes.CornerTopLeft
                        or TileTypes.CornerTopRight => _wallsTilemap, 
                    
                    TileTypes.TorchTop 
                        or TileTypes.TorchLeft => _decorationTilemap,
                    
                    TileTypes.DoorTopLeft 
                        or TileTypes.DoorTopRight
                        or TileTypes.DoorSideLeft
                        or TileTypes.DoorSideRight => _wallsTilemap,
                    
                    _ => _floorTilemap
                };
            }

            private void DrawHorizontalCorridor(RoomNode a, RoomNode b, Boolean isRight)
            {
                RoomNode left = isRight ? a : b;
                RoomNode right = isRight ? b : a;
                Int32 startX = left.GridPosition.x + left.RoomSize - 1;
                Int32 endX = right.GridPosition.x + 1;
                Int32 yCenter = left.GridPosition.y + left.RoomSize / 2;
                for (Int32 x = startX; x <= endX - 1; x++)
                {
                    PaintTile(new Vector3Int(x, yCenter, 0), TileTypes.Floor, false);
                    PaintTile(new Vector3Int(x, yCenter - 1, 0), TileTypes.Floor, false);
                    
                    TileTypes top = TileTypes.WallTop;
                    TileTypes bot = TileTypes.WallBottom;
                    
                    if (x == startX)
                    {
                        top = TileTypes.WallTop;
                        bot = TileTypes.CornerTopRight;
                    }
                    else if (x == endX - 1)
                    {
                        top = TileTypes.WallTop;
                        bot = TileTypes.CornerTopLeft;
                    }

                    PaintTile(new Vector3Int(x, yCenter + 1, 0), top, false);
                    PaintTile(new Vector3Int(x, yCenter - 2, 0), bot, false);
                }
            }

            public void PaintTile(Vector3Int pos, TileTypes type, Boolean isFlipped)
            {
                if (!IsWall(type))
                {
                    _wallTiles.RemoveAll(t => t.pos == pos);
                }

                if (!_tileLookup.TryGetValue(type, out List<TileBase> tiles) || tiles.Count == 0)
                    return;

                if (type == TileTypes.Floor)
                    ClearTile(pos);

                Tilemap target = GetTilemapForType(type);
                TileBase tile = tiles[_rng.Next(tiles.Count)];

                target.SetTile(pos, tile);

                if (isFlipped)
                {
                    Matrix4x4 flip = Matrix4x4.TRS(
                        Vector3.zero,
                        Quaternion.identity,
                        new Vector3(-1, 1, 1)
                    );
                    target.SetTransformMatrix(pos, flip);
                }
                else
                {
                    target.SetTransformMatrix(pos, Matrix4x4.identity);
                }

                if (IsWall(type))
                    _wallTiles.Add((pos, type));
            }

            private Boolean IsWall(TileTypes type)
            {
                return type switch
                {
                    TileTypes.WallLeft
                        or TileTypes.WallRight
                        or TileTypes.WallTop
                        or TileTypes.WallBottom
                        or TileTypes.CornerTopLeft
                        or TileTypes.CornerTopRight 
                        or TileTypes.DoorTopLeft 
                        or TileTypes.DoorTopRight
                        or TileTypes.DoorSideLeft
                        or TileTypes.DoorSideRight => true,
                    
                    _ => false
                };
            }

            private void ClearTile(Vector3Int pos)
            {
                _wallsTilemap.SetTile(pos, null);
            }

            private void DrawVerticalCorridor(RoomNode a, RoomNode b, Boolean isUp)
            {
                RoomNode bottom = isUp ? a : b;
                RoomNode top = isUp ? b : a;
                Int32 startY = bottom.GridPosition.y + bottom.RoomSize - 1;
                Int32 endY = top.GridPosition.y + 1;
                Int32 xCenter = bottom.GridPosition.x + bottom.RoomSize / 2;
                for (Int32 y = startY; y <= endY - 1; y++)
                {
                    PaintTile(new Vector3Int(xCenter, y, 0), TileTypes.Floor, false);
                    PaintTile(new Vector3Int(xCenter - 1, y, 0), TileTypes.Floor, false);
                    TileTypes left = TileTypes.WallLeft;
                    TileTypes right = TileTypes.WallRight;
                    if (y == startY)
                    {
                        left = TileTypes.WallTop;
                        right = TileTypes.WallTop;
                    }
                    else if (y == endY - 1)
                    {
                        left = TileTypes.CornerTopLeft;
                        right = TileTypes.CornerTopRight;
                    }

                    PaintTile(new Vector3Int(xCenter + 1, y, 0), right, false);
                    PaintTile(new Vector3Int(xCenter - 2, y, 0), left, false);
                }
            }

            private (Vector2Int pos, TileTypes type) GetRandomRoomPositionOnWall(
                RoomNode room)
            {
                Int32 minX = room.GridPosition.x;
                Int32 minY = room.GridPosition.y;
                Int32 maxX = minX + room.RoomSize - 1;
                Int32 maxY = minY + room.RoomSize - 1;

                List<(Vector3Int pos, TileTypes type)> wallsInRoom = new();

                foreach ((Vector3Int pos, TileTypes type) tile in _wallTiles)
                {
                    Vector3Int p = tile.pos;

                    if (p.x >= minX && p.x <= maxX &&
                        p.y >= minY && p.y <= maxY)
                    {
                        wallsInRoom.Add(tile);
                    }
                }

                if (wallsInRoom.Count == 0)
                    return (room.GridPosition, TileTypes.WallTop);

                Int32 idx = _rng.Next(wallsInRoom.Count);
                return ((Vector2Int) wallsInRoom[idx].pos, wallsInRoom[idx].type);
            }

            
            private void DrawTorches(List<RoomNode> roomGraph)
            {
                List<(RoomNode room, Int32 torchCount)> torchesCount = CalculateTorchCount(roomGraph);

                for (Int32 i = 0; i < torchesCount.Count; i++)
                {
                    for (Int32 j = 0; j < torchesCount[i].torchCount; j++)
                    {
                        (Vector2Int pos, TileTypes type) = GetRandomRoomPositionOnWall(torchesCount[i].room);
                        switch (type)
                        {
                            case TileTypes.WallTop:
                                PaintTile((Vector3Int) pos, TileTypes.TorchTop, false);
                                break;
                            case TileTypes.WallLeft:
                                PaintTile((Vector3Int) pos + -Vector3Int.left, TileTypes.TorchLeft, false);
                                break;
                            case TileTypes.WallRight:
                                PaintTile((Vector3Int) pos + Vector3Int.left, TileTypes.TorchLeft, true);
                                break;
                        }
                    }
                }
            }

            private List<(RoomNode room, Int32 torchCount)> CalculateTorchCount(List<RoomNode> roomGraph)
            {
                List<(RoomNode room, Int32 torchCount)> torchesCount = new();
                
                foreach (RoomNode room in roomGraph)
                {
                    Int32 torchCount = 0;
                    for (Int32 x = 0; x < room.RoomSize; x++)
                    for (Int32 y = 0; y < room.RoomSize; y++)
                    {
                        if (_rng.Next(100) < _torchSpawnChance)
                            torchCount++;
                    }
                    torchesCount.Add((room, torchCount));
                }
                
                return torchesCount;
            }

            public List<TileList> GetTilesList()
            {
                return _tiles;
            }
        }
    }