using System;
using System.Collections.Generic;
using UnityEngine.Tilemaps;

namespace MapGeneration
{
    [Serializable]
    public class TileList
    {
        public TileTypes Type;
        public List<Tile> Prefabs;
    }
}