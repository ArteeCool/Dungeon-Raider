using System;
using System.Collections.Generic;
using Room;
using UnityEngine;

namespace MapGeneration
{
    public class RoomNode
    {
        public Int32 Id;
        public RoomType Type;
        public Int32 RoomSize;
        public Vector2Int GridPosition;
        public readonly List<RoomNode> Connections = new();
        
        public BaseRoomController Controller;
    }
}