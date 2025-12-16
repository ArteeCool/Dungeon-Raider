using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace MapGeneration
{
    public class MapGenerator : MonoBehaviour
    {
        public Boolean IsSeedReceived { get; private set; }

        public List<RoomNode> SpawnedRooms => _roomGraph;
        
        public event Action<List<RoomNode>> MapGenerated; 
        
        [SerializeField] private MapGeneratorSettings _settings;

        [Header("View Reference")]
        [SerializeField] private MapRenderer _mapRenderer;
        
        private Random _rng;
        private readonly List<RoomNode> _roomGraph = new();
        private readonly HashSet<Vector2Int> _occupied = new();
        private Queue<RoomType> _roomDeck; 
        private Dictionary<RoomType, RoomProfile> _profileLookup;

        public void GenerateMap()
        {
            _rng = new Random(_settings.Seed);
            _roomGraph.Clear();
            _occupied.Clear();

            GenerateGraph();
            
            _mapRenderer.Render(_roomGraph, _rng);
            MapGenerated?.Invoke(_roomGraph);
        }

        private void GenerateGraph()
        {
            BuildRoomDeck();
            
            _profileLookup = _settings.RoomProfiles.ToDictionary(x => x.Type, x => x);
            
            Int32 startSize = 10;
            if (_profileLookup.TryGetValue(RoomType.Start, out RoomProfile startProfile))
            {
                startSize = _rng.Next(startProfile.SizeMin, startProfile.SizeMax);
            }
            startSize += startSize % 2;
            
            RoomNode startRoomNode = new()
            {
                Id = 0,
                Type = RoomType.Start,
                GridPosition = Vector2Int.zero,
                RoomSize = startSize
            };

            _roomGraph.Add(startRoomNode);
            MarkOccupied(new RectInt(startRoomNode.GridPosition.x, startRoomNode.GridPosition.y, startRoomNode.RoomSize, startRoomNode.RoomSize));

            RoomNode currentNode = startRoomNode;

            while (_roomDeck.Count > 0)
            {
                Boolean roomPlaced = false;
                const Int32 maxTries = 10;
                
                RoomType candidateType = _roomDeck.Peek();
                
                if (!_profileLookup.TryGetValue(candidateType, out RoomProfile profile))
                {
                    profile = new RoomProfile { SizeMin = 6, SizeMax = 10 }; 
                }
                
                for (Int32 attempt = 0; attempt < maxTries; attempt++)
                {
                    Int32 size = _rng.Next(profile.SizeMin, profile.SizeMax);
                    size += size % 2;
                    
                    Vector2Int offset = GetRandomAlignedOffset(currentNode.RoomSize, size);
                    Vector2Int newPosition = currentNode.GridPosition + offset;
                    
                    if (!IsOccupied(newPosition, size))
                    {
                        _roomDeck.Dequeue(); 

                        RoomNode newRoomNode = new()
                        {
                            Id = _roomGraph.Count,
                            Type = candidateType,
                            GridPosition = newPosition,
                            RoomSize = size
                        };

                        ConnectRooms(currentNode, newRoomNode);
                        _roomGraph.Add(newRoomNode);
                        MarkOccupied(new RectInt(newRoomNode.GridPosition.x, newRoomNode.GridPosition.y, newRoomNode.RoomSize, newRoomNode.RoomSize));

                        if (_rng.Next(100) < 50 && currentNode.Connections.Count > 0)
                        {
                            RoomNode randomConnection = currentNode.Connections[_rng.Next(currentNode.Connections.Count)];
                            if (randomConnection != startRoomNode) currentNode = randomConnection;
                        }
                        else
                        {
                            currentNode = newRoomNode;
                        }

                        roomPlaced = true;
                        break;
                    }
                }

                if (!roomPlaced)
                {
                    currentNode = _roomGraph[_rng.Next(_roomGraph.Count)];
                }
            }
            
            if (_roomGraph.Count > 0)
            {
                _roomGraph[^1].Type = RoomType.Portal;
            }
        }
        
        private void BuildRoomDeck()
        {
            List<RoomType> deckList = new();

            foreach (RoomProfile def in _settings.RoomProfiles)
            {
                if(def.Type == RoomType.Start) continue;

                for (Int32 i = 0; i < def.Count; i++)
                {
                    deckList.Add(def.Type);
                }
            }
            
            Int32 n = deckList.Count;
            while (n > 1)
            {
                n--;
                Int32 k = _rng.Next(n + 1);
                (deckList[k], deckList[n]) = (deckList[n], deckList[k]);
            }

            _roomDeck = new Queue<RoomType>(deckList);
        }

        private static void ConnectRooms(RoomNode a, RoomNode b)
        {
            if (!a.Connections.Contains(b)) a.Connections.Add(b);
            if (!b.Connections.Contains(a)) b.Connections.Add(a);
        }

        private Vector2Int GetRandomAlignedOffset(Int32 currentSize, Int32 newSize)
        {
            Int32 directionIdx = _rng.Next(4);
            Int32 margin = _settings.Margin;
    
            Int32 centerOffset = (currentSize - newSize) / 2;

            return directionIdx switch
            {
                0 => new Vector2Int(centerOffset, currentSize + margin),
                1 => new Vector2Int(centerOffset, -newSize - margin),
                2 => new Vector2Int(-newSize - margin, centerOffset),
                3 => new Vector2Int(currentSize + margin, centerOffset),
                _ => Vector2Int.zero
            };
        }

        private Boolean IsOccupied(Vector2Int position, Int32 size)
        {
            for (Int32 x = 0; x < size; x++)
            for (Int32 y = 0; y < size; y++)
                if (_occupied.Contains(position + new Vector2Int(x, y)))
                    return true;

            return false;
        }

        private void MarkOccupied(RectInt area)
        {
            for (Int32 x = area.xMin; x < area.xMax; x++)
            for (Int32 y = area.yMin; y < area.yMax; y++)
                _occupied.Add(new Vector2Int(x, y));
        }

        public void SetSeed(Int32 seed)
        {
            _settings.Seed = seed;
            IsSeedReceived = true;
        }

        public Int32 GetSeed()
        {
            return _settings.Seed;
        }
    }
}