using System;
using Projectiles;
using UnityEngine;

namespace Weapons
{
    [Serializable]
    public class WeaponSettings
    {
        public WeaponType Type;
        
        public Sprite Sprite;
        public Sprite BulletSprite;
        
        public Single Range;
        public Single Damage;
        public Single FireRate;
        public Single BulletSpeed;
        public Single BulletSize;
        public Single BulletLifetime = 3.0f;
        public Single RecoilDuration = 1.0f;
        public Single RecoilAngle;
        
        public Vector2 PositionOffset;
        public Vector2 MuzzleOffset;

        public ProjectileData ProjectileSettings;

        public Boolean IsAutomatic;
    }
}