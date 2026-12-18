using Features.CameraModule.Scripts.Models;
using Unity.Cinemachine;
using UnityEngine;

namespace Features.CameraModule.Scripts {
    // On the third-person camera: pulls it along its line toward the player's eye when an obstacle (CameraObstacleModel)
    // is in the way, so it never looks from inside the rock the player walks on. In at once, back out smoothly. The view's
    // direction stays.
    public sealed class CameraObstacleAvoidance : CinemachineExtension {
        [Tooltip("The camera keeps this far from the obstacle, metres.")]
        [SerializeField, Min(0.01f)] private float _radius = 0.25f;
        [Tooltip("It never comes closer to the eye than this, metres.")]
        [SerializeField, Min(0f)] private float _minDistance = 1.2f;
        [Tooltip("How fast it goes back out once the way is free, seconds.")]
        [SerializeField, Min(0.01f)] private float _returnSeconds = 0.35f;

        private CameraObstacleModel _obstacles;
        private float _share = 1f;

        public void Bind(CameraObstacleModel obstacles) =>
            _obstacles = obstacles;

        protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam,
            CinemachineCore.Stage stage, ref CameraState state, float deltaTime) {
            if (stage != CinemachineCore.Stage.Body || _obstacles == null || vcam.Follow == null)
                return;

            if (_obstacles.Colliders.Count == 0 && _share >= 1f)
                return;

            Vector3 eye = vcam.Follow.position;
            Vector3 place = state.RawPosition;
            float distance = Vector3.Distance(eye, place);
            if (distance < 0.01f)
                return;

            float free = CameraObstacleReach.Share(eye, place, _obstacles.Colliders, _radius);
            float target = Mathf.Max(free, Mathf.Min(_minDistance / distance, 1f));
            _share = target < _share || deltaTime < 0f
                ? target
                : Mathf.Lerp(_share, target, 1f - Mathf.Exp(-deltaTime / _returnSeconds));
            if (_share > 0.999f)
                _share = 1f;

            state.RawPosition = Vector3.Lerp(eye, place, _share);
        }
    }
}
