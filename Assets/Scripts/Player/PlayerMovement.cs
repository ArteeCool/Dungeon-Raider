using System;
using Fusion;
using Networking;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(PlayerInputHandler), typeof(BoxCollider2D), typeof(ReferencesHolder))]
    public class PlayerMovement : NetworkBehaviour
    {
        private static readonly Int32 MoveSpeed = Animator.StringToHash("MoveSpeed");
        
        [Header("References")] 
        [SerializeField] private Animator _animator;
        [SerializeField] private SpriteRenderer _visuals;
        
        [Header("Settings")]
        [SerializeField] private Single _speed = 5f;
        [SerializeField] private Single _animationSpeedMultiplier;
        [SerializeField] private Single _pushOutColliderForce;
        [SerializeField] private LayerMask _collisionLayer;
        
        private BoxCollider2D _collider;
        private Vector3 _originalScale;
        
        private const Single SkinWidth = 0.01f;
        
        [Networked] private Boolean IsFacingRight { get; set; }
        
        private void Awake()
        {
            _collider = GetComponent<BoxCollider2D>();
        }

        public override void FixedUpdateNetwork()
        {
            if (GetInput(out NetworkInputData data))
            {
                ProcessMoveInput(data.MoveVector2);
                
                IsFacingRight = data.AimDirection.x > 0;
            }
        }

        public override void Render()
        {
            ApplyVisuals();
        }

        private void ApplyVisuals()
        {
            _visuals.flipX = !IsFacingRight;
        }

        private void ProcessMoveInput(Vector2 input)
        {
            Vector2 velocity = input.normalized * _speed;

            if (_animator)
            {
                Single facingDir = _visuals.flipX ? -1f : 1f;

                Single directionMultiplier = 1f;

                if (Mathf.Abs(input.x) > 0.01f)
                {
                    if (!Mathf.Approximately(Mathf.Sign(input.x), facingDir))
                    {
                        directionMultiplier = -1f;
                    }
                }

                _animator.SetFloat(MoveSpeed, velocity.magnitude * _animationSpeedMultiplier * directionMultiplier);
            }

            Vector2 delta = velocity * Runner.DeltaTime;

            MoveAxis(new Vector2(delta.x, 0));
            MoveAxis(new Vector2(0, delta.y));
        }

        private void MoveAxis(Vector2 delta)
        {
            Single distance = Mathf.Abs(delta.x + delta.y);

            Vector2 dir = delta.normalized;

            RaycastHit2D hit = Physics2D.BoxCast(
                (Vector2)transform.position + _collider.offset,
                _collider.size,
                0f,
                dir,
                distance + SkinWidth,
                _collisionLayer
            );

            if (hit.collider != null)
            {
                Single moveDist = Mathf.Max(hit.distance - SkinWidth, 0f);
                transform.Translate(dir * moveDist);
                
                if (hit.distance < SkinWidth)
                {
                    transform.Translate(hit.normal * SkinWidth * _pushOutColliderForce);
                }
            }
            else
            {
                transform.Translate(delta);
            }
        }
    }
}