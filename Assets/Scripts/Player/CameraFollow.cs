using System;
using UnityEngine;

namespace Player
{ 
    [RequireComponent(typeof(ReferencesHolder))]
    public class CameraFollow : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _target;

        [Header("Follow Settings")]
        [SerializeField] private Single _lerpForce = 5f;

        [Header("Camera Box Settings")]
        [SerializeField] private Vector2 _cameraBoxScale = new(5f, 5f);

        private ReferencesHolder _referencesHolder;

        private void Awake()
        {
            _referencesHolder = GetComponent<ReferencesHolder>();
        }

        private void LateUpdate()
        {
            FollowTarget();
        }

        private void FollowTarget()
        {
            if (!_referencesHolder.Camera || !_target) return;

            Vector2 camPos = _referencesHolder.Camera.transform.position;
            Vector2 halfBox = _cameraBoxScale / 2f;

            Single minX = camPos.x - halfBox.x;
            Single maxX = camPos.x + halfBox.x;
            Single minY = camPos.y - halfBox.y;
            Single maxY = camPos.y + halfBox.y;

            Vector3 newCamPos = _referencesHolder.Camera.transform.position;

            if (_target.position.x > maxX)
                newCamPos.x += _target.position.x - maxX;
            else if (_target.position.x < minX)
                newCamPos.x -= minX - _target.position.x;

            if (_target.position.y > maxY)
                newCamPos.y += _target.position.y - maxY;
            else if (_target.position.y < minY)
                newCamPos.y -= minY - _target.position.y;

            _referencesHolder.Camera.transform.position = Vector3.Slerp(
                _referencesHolder.Camera.transform.position,
                newCamPos,
                _lerpForce * Time.deltaTime
            );
        }
    }
}
