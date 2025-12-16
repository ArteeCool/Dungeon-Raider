using System;
using System.Collections.Generic;
using UnityEngine;

namespace MapGeneration
{
    [Serializable]
    public class MapGeneratorSettings
    {
        [Header("Main")] 
        public Int32 Seed;
        public Int32 RoomCount = 10;
        
        [Header("Room")]
        public Int32 RoomSizeMin = 12;
        [SerializeField] public Int32 RoomSizeMax = 12;
        
        [Header("Margins")]
        public Int32 Margin = 2;
        
        [Header("Rooms")] 
        public List<RoomProfile> RoomProfiles; 
    }
}