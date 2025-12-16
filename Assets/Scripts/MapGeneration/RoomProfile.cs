using System;
using UnityEngine;

namespace MapGeneration
{
    [Serializable]
    public class RoomProfile
    {
        public RoomType Type;

        [Header("Generation Settings")]
        public Int32 Count;
        
        [Header("Size Settings")]
        public Int32 SizeMin;
        public Int32 SizeMax;
    }
}