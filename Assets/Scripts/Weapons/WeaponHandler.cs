using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Weapons
{
    public class WeaponHandler : MonoBehaviour
    {
        [SerializeField] private List<WeaponSettings> _weapons;
        [SerializeField] private Weapon _weapon;
        
        private Int32 _currentWeaponIndex;

        private void Start()
        {
            SwitchWeapon();
        }

        private void SwitchWeapon()
        {
            _currentWeaponIndex = (_currentWeaponIndex + 1) % _weapons.Count;
            _weapon.SetWeaponSettings(_weapons[_currentWeaponIndex]);
            
            RegisterSprites();
        }

        private void RegisterSprites()
        {
            IEnumerable<Sprite> projectiles = _weapons.Select(x => x.ProjectileSettings).ToList().Select(x => x.Sprite);
            
            Dictionary<Int32, Sprite> registeredSprites = new();
            
            IEnumerable<Sprite> enumerable = projectiles as Sprite[] ?? projectiles.ToArray();
            
            for (Int32 i = 0; i < enumerable.Count(); i++)
            {
                registeredSprites.Add(i, enumerable.ElementAt(i));
            }
            
            SceneReferencesHolder.Instance.ProjectileSystem.RegisterSprites(registeredSprites);
        }
    }
}
