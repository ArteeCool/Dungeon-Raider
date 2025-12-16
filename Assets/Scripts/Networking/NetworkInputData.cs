using Fusion;
using UnityEngine;

namespace Networking
{
    public struct NetworkInputData : INetworkInput
    {
        public Vector2 MoveVector2;
        public Vector2 AimDirection;
        public NetworkButtons Buttons;
    }
}

public enum InputButtons {
    Fire = 0
}