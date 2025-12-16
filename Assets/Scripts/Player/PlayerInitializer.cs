using Fusion;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(ReferencesHolder))]
    public class PlayerInitializer : NetworkBehaviour
    {
        private ReferencesHolder _referencesHolder;

        private void Awake()
        {
            _referencesHolder = GetComponent<ReferencesHolder>();
        }

        public override void Spawned()
        {
            Vector3 spawnPosition = transform.position;

            AssignCameraPosition(spawnPosition);
            AssignReferences();
        }

        private void AssignCameraPosition(Vector3 position)
        {
            if (SceneReferencesHolder.Instance != null && SceneReferencesHolder.Instance.Camera != null)
            {
                var camTransform = SceneReferencesHolder.Instance.Camera.transform;
                camTransform.position = new Vector3(position.x, position.y, camTransform.position.z);
            }
        }

        private void AssignReferences()
        {
            if (HasInputAuthority && SceneReferencesHolder.Instance != null) 
            {
                _referencesHolder.SetCamera(SceneReferencesHolder.Instance.Camera);
            }
        }
    }
}