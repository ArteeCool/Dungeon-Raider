using System;
using MapGeneration;
using UnityEngine;

namespace Room
{
    [Serializable]
    public class RoomPrefab
    {
        public RoomType Type;
        public GameObject Prefab;
    }
}