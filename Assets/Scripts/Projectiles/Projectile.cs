using System;
using UnityEngine;

namespace Projectiles
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;
    
        private Vector2 _cachedSpriteBounds; 
        private Sprite _lastSprite;
        
        public void InitVisuals(Sprite sprite, Vector2 targetSize)
        {
            _spriteRenderer.sprite = sprite;
            UpdateSize(targetSize);
        }

        private void UpdateSize(Vector2 targetSize)
        {
            if (_spriteRenderer.sprite == null) return;

            if (_spriteRenderer.sprite != _lastSprite)
            {
                _lastSprite = _spriteRenderer.sprite;
                _cachedSpriteBounds = _spriteRenderer.sprite.bounds.size; 
            }

            if (_cachedSpriteBounds.x <= 0.0001f || _cachedSpriteBounds.y <= 0.0001f) 
            {
                transform.localScale = new Vector3(targetSize.x, targetSize.y, 1f);
                return;
            }

            Single scaleX = targetSize.x / _cachedSpriteBounds.x;
            Single scaleY = targetSize.y / _cachedSpriteBounds.y;

            transform.localScale = new Vector3(scaleX, scaleY, 1f);
        }
    }
}