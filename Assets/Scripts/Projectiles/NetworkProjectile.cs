using System;
using Fusion;
using UnityEngine;

namespace Projectiles
{
    public struct NetworkProjectile : INetworkStruct
    {
        public Vector2 Position;
        public Vector2 Direction;
        public Vector2 Size;

        public Single AngleOffset;        
        public Single Speed;
        public Single Damage;

        public Int32 Team;
        public Int32 SpriteIndex;
        
        public NetworkId Owner;
        
        public Boolean Active;
        
        public TickTimer LifeTimer;
    }
}