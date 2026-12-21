using System;
using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Body;
using Features.CharacterMovableModule.Scripts.Models;
using UnityEngine;
using Zenject;

namespace Features.CameraModule.Scripts.ViewFade {
    // Tells the shaders with the view fade (ViewFade.hlsl) where the third-person camera and the local player's body are,
    // right after the camera has moved. In every other view the fade is off.
    public sealed class CameraViewFade : IInitializable, IDisposable {
        private const float REFERENCE_HEIGHT = 1080f;

        private static readonly int CAMERA = Shader.PropertyToID("_ViewFadeCamera");
        private static readonly int BODY = Shader.PropertyToID("_ViewFadeBody");
        private static readonly int NEAR = Shader.PropertyToID("_ViewFadeNear");
        private static readonly int WAY = Shader.PropertyToID("_ViewFadeWay");

        private readonly ViewFadeConfiguration _configuration;
        private readonly CharacterMovableModel _characterMovableModel;
        private readonly IGameCameraService _gameCameraService;
        private readonly FreeCameraModel _freeCameraModel;
        private readonly CinematicCameraModel _cinematicCameraModel;

        private float _strength;

        public CameraViewFade(ViewFadeConfiguration configuration, CharacterMovableModel characterMovableModel,
            IGameCameraService gameCameraService, FreeCameraModel freeCameraModel, CinematicCameraModel cinematicCameraModel) {
            _configuration = configuration;
            _characterMovableModel = characterMovableModel;
            _gameCameraService = gameCameraService;
            _freeCameraModel = freeCameraModel;
            _cinematicCameraModel = cinematicCameraModel;
        }

        public void Initialize() =>
            _gameCameraService.CameraMoved += OnCameraMoved;

        public void Dispose() {
            _gameCameraService.CameraMoved -= OnCameraMoved;
            Shader.SetGlobalVector(CAMERA, Vector4.zero);
        }

        private void OnCameraMoved() {
            CharacterMovableBase movable = _characterMovableModel.LocalMovable;
            IMovableBody body = movable != null ? movable.DrivenBody : null;
            Camera camera = _gameCameraService.OutputCamera;
            if (body == null || camera == null) {
                _strength = 0f;
                Shader.SetGlobalVector(CAMERA, Vector4.zero);
                return;
            }

            _strength = Mathf.MoveTowards(_strength, IsPlayerView() ? 1f : 0f, Time.deltaTime / _configuration.SwitchSeconds);
            float dotPixels = Mathf.Max(1f, Mathf.Round(_configuration.DotPixels * camera.pixelHeight / REFERENCE_HEIGHT));
            Shader.SetGlobalVector(CAMERA, With(camera.transform.position, _strength));
            Shader.SetGlobalVector(BODY, With(body.Position, _configuration.WayEndMeters));
            Shader.SetGlobalVector(NEAR, new Vector4(_configuration.GoneMeters, _configuration.SolidMeters));
            Shader.SetGlobalVector(WAY, new Vector4(_configuration.WayRadius, _configuration.WayEdgeRadius,
                _configuration.DotsLeft, dotPixels));
        }

        private bool IsPlayerView() =>
            _gameCameraService.ActiveId == CameraIds.TPCamera && _freeCameraModel.IsActive == false
            && _cinematicCameraModel.IsActive == false;

        private static Vector4 With(Vector3 point, float w) =>
            new(point.x, point.y, point.z, w);
    }
}
