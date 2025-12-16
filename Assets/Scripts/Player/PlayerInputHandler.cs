using System;
using Fusion;
using Networking;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(ReferencesHolder))]
    public class PlayerInputHandler : NetworkBehaviour, IInputPropagator
    {
        public Vector2 MoveVector2 { get; private set; }
        public Vector2 MousePosition { get; private set; }
        public Boolean IsFiring { get; private set; }
        
        private ReferencesHolder _referencesHolder;
        private GameInput _input;

        private void Awake()
        {
            _referencesHolder = GetComponent<ReferencesHolder>();
        }

        private void OnEnable()
        {
            _input ??= new GameInput();
    
            _input.Player.Walk.performed += ctx => MoveVector2 = ctx.ReadValue<Vector2>();
            _input.Player.Walk.canceled += _ => MoveVector2 = Vector2.zero;

            _input.Player.MousePosition.performed += ctx => MousePosition = ctx.ReadValue<Vector2>();
            
            _input.Player.Shoot.performed += _ => IsFiring = true;
            _input.Player.Shoot.canceled += _ => IsFiring = false;

            _input.Player.Enable();

            NetworkCallbacksReceiver.AddInputPropagator(this);
        }

        private void OnDisable()
        {
            _input?.Player.Disable();
            NetworkCallbacksReceiver.RemoveInputPropagator(this);
        }

        public void PropagateInput(ref NetworkInputData data)
        {
            data.MoveVector2 = MoveVector2;

            if (_referencesHolder.Camera != null)
            {
                Vector3 worldPos = _referencesHolder.Camera.ScreenToWorldPoint(MousePosition);
                Vector2 direction = (worldPos - transform.position).normalized;
                data.AimDirection = direction;
            }
            
            data.Buttons.Set(InputButtons.Fire, IsFiring);
        }
    }
}