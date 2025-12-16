using System;
using System.Collections.Generic;
using System.Linq;
using Fusion;
using UnityEngine;

namespace Projectiles
{
    public class ProjectileSystem : NetworkBehaviour
    {
        [Header("References")]
        [SerializeField] private Projectile _bulletPrefab;

        private Sprite[] _registeredSprites;
        private Projectile[] _projectiles;
        private const Int32 ProjectilesCapacity = 128;
        private readonly Queue<Projectile> _projectilesPool = new();
        
        private readonly RaycastHit2D[] _hitBuffer = new RaycastHit2D[10]; 

        [Networked] [Capacity(ProjectilesCapacity)] private NetworkArray<NetworkProjectile> ProjectilesData { get; }

        public void RegisterSprites(Dictionary<Int32, Sprite> sprites)
        {
            _registeredSprites = sprites.OrderBy(x => x.Key).Select(x => x.Value).ToArray();
        }

        public override void Spawned()
        {
            _projectiles = new Projectile[ProjectilesCapacity];
            for (Int32 i = 0; i < ProjectilesCapacity; i++)
            { 
                Projectile p = Instantiate(_bulletPrefab, transform);
                p.gameObject.SetActive(false);
                _projectilesPool.Enqueue(p);
            }
        }

        public override void FixedUpdateNetwork()
        {
            if (!Object.HasStateAuthority) return;

            Single dt = Runner.DeltaTime;

            for (Int32 i = 0; i < ProjectilesData.Length; i++)
            {
                NetworkProjectile projectile = ProjectilesData[i];

                if (!projectile.Active) continue;

                if (projectile.LifeTimer.Expired(Runner))
                {
                    DeactivateProjectile(i);
                    continue;
                }
                
                Single moveDistance = projectile.Speed * dt;
                Vector2 movement = projectile.Direction * moveDistance;
                
                Single angle = Mathf.Atan2(projectile.Direction.y, projectile.Direction.x) * Mathf.Rad2Deg;

                Int32 hitCount = Physics2D.BoxCastNonAlloc(
                    projectile.Position,
                    projectile.Size,
                    angle + projectile.AngleOffset,
                    projectile.Direction,
                    _hitBuffer,
                    moveDistance
                );

                Boolean hitValidTarget = false;

                for (Int32 h = 0; h < hitCount; h++)
                {
                    RaycastHit2D hit = _hitBuffer[h];
                    
                    if (_projectiles[i] != null && hit.collider.gameObject == _projectiles[i].gameObject) continue;

                    NetworkObject hitNo = hit.collider.GetComponentInParent<NetworkObject>();
    
                    if (hitNo != null && hitNo.Id == projectile.Owner) continue;

                    hitValidTarget = true;
                    break; 
                }

                if (hitValidTarget)
                {
                    DeactivateProjectile(i);
                    continue;
                }
                
                projectile.Position += movement;
                
                ProjectilesData.Set(i, projectile);
            }
        }

        private void DeactivateProjectile(Int32 index)
        {
            ProjectilesData.Set(index, default);
        }

        public override void Render()
        {
            for (Int32 i = 0; i < ProjectilesData.Length; i++)
            {
                NetworkProjectile projectile = ProjectilesData[i];

                if (_projectiles[i] == null && projectile.Active)
                {
                    if (_projectilesPool.Count > 0) 
                    {
                        Projectile p = _projectilesPool.Dequeue();
                        p.InitVisuals(_registeredSprites[projectile.SpriteIndex], projectile.Size);
                        p.gameObject.SetActive(true);
                        _projectiles[i] = p;
                    }
                }

                if (_projectiles[i] != null)
                {
                    if (!projectile.Active)
                    {
                        _projectiles[i].gameObject.SetActive(false);
                        _projectilesPool.Enqueue(_projectiles[i]);
                        _projectiles[i] = null;
                    }
                    else
                    {
                        Vector2 velocity = projectile.Direction * projectile.Speed;
                        Vector2 positionAtEndOfTick = projectile.Position;
                        Vector2 positionAtStartOfTick = positionAtEndOfTick - (velocity * Runner.DeltaTime);

                        _projectiles[i].transform.position = Vector2.Lerp(positionAtStartOfTick, positionAtEndOfTick, Runner.LocalAlpha);

                        Single angle = Mathf.Atan2(projectile.Direction.y, projectile.Direction.x) * Mathf.Rad2Deg;
                        _projectiles[i].transform.rotation = Quaternion.Euler(0, 0, angle + projectile.AngleOffset);
                    }
                }
            }
        }

        public void CreateProjectile(Vector2 position, Vector2 direction, ProjectileData data, NetworkObject owner)
        {
            for (Int32 i = 0; i < ProjectilesData.Length; i++)
            {
                NetworkProjectile existing = ProjectilesData[i];
                if (existing.Active) continue;
                
                NetworkProjectile newProjectile = new()
                {
                    Position = position,
                    Direction = direction,
                    LifeTimer = TickTimer.CreateFromSeconds(Runner, data.LifeTime),
                    Active = true,
                    Size = data.Size,
                    Team = data.Team,
                    Owner = owner.Id,
                    Speed = data.Speed,
                    Damage = data.Damage,
                    AngleOffset = data.AngleOffset,
                    SpriteIndex = Array.IndexOf(_registeredSprites, data.Sprite)
                };
                
                ProjectilesData.Set(i, newProjectile);
                break;
            }
        }
    }
}