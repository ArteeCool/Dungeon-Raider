using System;
using UnityEngine;

namespace Projectiles
{
    [Serializable]
    public class ProjectileData
    {
        public Sprite Sprite;
        
        public Single Speed;
        public Single Damage;
        public Single LifeTime;
        public Single AngleOffset;
        
        public Vector2 Size;

        public Int32 Team;
        
        public Boolean CanAttackAllies;
    }
}