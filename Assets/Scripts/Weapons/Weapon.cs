using System;
using Fusion;
using Networking;
using UnityEngine;

namespace Weapons
{
    public class Weapon : NetworkBehaviour
    {
        [Header("Settings")] 
        [SerializeField] private LayerMask _layerMask;
        
        [Header("References")]
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private Transform _anchor;
        
        private WeaponSettings _settings;
        private Vector3 _anchorOffset;
        private Vector3 _anchorOffsetFlipped;

        [Networked] private Single WeaponAngle { get; set; }
        [Networked] private Boolean IsFacingRight { get; set; }
        [Networked] private NetworkButtons PreviousButtons { get; set; }
        
        private Single _recoilTimer;
        private Single _currentRecoilAngle;
        private Single _fireRateTimer;

        public override void FixedUpdateNetwork()
        {
            if (_settings == null) return;

            if (GetInput(out NetworkInputData data))
            {
                if (data.AimDirection != Vector2.zero)
                {
                    WeaponAngle = Mathf.Atan2(data.AimDirection.y, data.AimDirection.x) * Mathf.Rad2Deg;
                    IsFacingRight = data.AimDirection.x > 0;
                }

                Boolean fireHeld = data.Buttons.IsSet(InputButtons.Fire);
                Boolean firePressed = fireHeld && !PreviousButtons.IsSet(InputButtons.Fire);

                if (CanFire(fireHeld, firePressed))
                {
                    Fire(data);
                }

                PreviousButtons = data.Buttons;
            }
        }

        private void Fire(NetworkInputData data)
        {
            _fireRateTimer = Runner.Tick + _settings.FireRate;

            StartRecoil();

            Vector3 muzzle = _settings.MuzzleOffset;
            if (!IsFacingRight)
                muzzle.y = -muzzle.y;

            SceneReferencesHolder.Instance.ProjectileSystem.CreateProjectile(
                _anchor.TransformPoint(muzzle),
                data.AimDirection.normalized,
                _settings.ProjectileSettings,
                Object
            );
        }

        private Boolean CanFire(Boolean fireHeld, Boolean firePressed)
        {
            if (Runner.Tick < _fireRateTimer)
                return false;

            if (_settings.IsAutomatic)
                return fireHeld;

            return firePressed;
        }
        
        public override void Render()
        {
            ApplyVisuals();
        }

        private void ApplyVisuals()
        {
            if (_settings == null) return;

            Quaternion baseRot = Quaternion.Euler(0f, 0f, WeaponAngle);

            if (_recoilTimer > 0f)
            {
                _recoilTimer -= Time.deltaTime;
                Single t = 1f - _recoilTimer / _settings.RecoilDuration;
                Single recoil = Mathf.Lerp(_currentRecoilAngle, 0f, t);

                baseRot = Quaternion.Euler(0f, 0f, WeaponAngle + recoil);
            }
            
            _anchor.rotation = baseRot;
            _spriteRenderer.flipY = !IsFacingRight; 
            _anchor.localPosition = IsFacingRight ? _anchorOffset : _anchorOffsetFlipped;
        }

        public void SetWeaponSettings(WeaponSettings weaponSettings)
        {
            _settings = weaponSettings;
            _fireRateTimer = Runner.Tick;
            ApplySettings();
        }

        private void ApplySettings()
        {
            if (_settings == null) return;
            _spriteRenderer.sprite = _settings.Sprite;
            _anchorOffset = _settings.PositionOffset;
            _anchorOffsetFlipped = new Vector3(-_anchorOffset.x, _anchorOffset.y, _anchorOffset.z);
            _anchor.localPosition = _anchorOffset;
        }
        
        private void StartRecoil()
        {
            if (_settings == null) return;

            Single sign = IsFacingRight ? 1f : -1f;
            _currentRecoilAngle = _settings.RecoilAngle * sign;
            _recoilTimer = _settings.RecoilDuration;
        }
    }
}