using Fusion;
using UnityEngine;

namespace Player
{
    public class ReferencesHolder : NetworkBehaviour
    {
        private Camera _camera;

        public Camera Camera => _camera;
        
        public void SetCamera(Camera cameraObject)
        {
            _camera = cameraObject;
        }
    }
}