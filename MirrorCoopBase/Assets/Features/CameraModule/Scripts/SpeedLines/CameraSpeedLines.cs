using System;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Body;
using Features.CharacterMovableModule.Scripts.Models;
using Features.FloatingControllerModule;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace Features.CameraModule.Scripts.SpeedLines {
    // Every frame on the local peer: while the local player's body moves fast (its own speed, a carrier's carry taken
    // off), thin streaks are born ahead along the flight and off its line, around the view, and fly back past the
    // player; more and brighter the faster. They live in one world-space particle system made from the configuration's
    // prefab; nothing goes over the network.
    public sealed class CameraSpeedLines : ILateTickable, IDisposable {
        private readonly SpeedLinesConfiguration _configuration;
        private readonly CharacterMovableModel _characterMovableModel;
        private readonly IGameCameraService _gameCameraService;
        private ParticleSystem _lines;
        private float _owed;

        public CameraSpeedLines(SpeedLinesConfiguration configuration, CharacterMovableModel characterMovableModel,
            IGameCameraService gameCameraService) {
            _configuration = configuration;
            _characterMovableModel = characterMovableModel;
            _gameCameraService = gameCameraService;
        }

        public void Dispose() {
            if (_lines != null)
                Object.Destroy(_lines.gameObject);
        }

        public void LateTick() {
            CharacterMovableBase movable = _characterMovableModel.LocalMovable;
            IMovableBody body = movable != null ? movable.DrivenBody : null;
            Camera camera = body != null ? _gameCameraService.OutputCamera : null;
            if (camera == null || _configuration.Prefab == null) {
                _owed = 0f;
                return;
            }

            Vector3 velocity = body.Velocity - CarrierVelocity(body);
            float speed = velocity.magnitude;
            float strength = Strength(speed, _configuration.StartSpeed, _configuration.FullSpeed);
            if (strength <= 0f) {
                _owed = 0f;
                return;
            }

            EnsureLines();
            _owed += _configuration.LinesPerSecond * strength * Time.deltaTime;
            Vector3 direction = velocity / speed;
            while (_owed >= 1f) {
                _owed -= 1f;
                Emit(camera.transform.position, direction, speed, strength);
            }
        }

        public static float Strength(float speed, float startSpeed, float fullSpeed) {
            if (fullSpeed <= startSpeed)
                return speed >= fullSpeed ? 1f : 0f;

            return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(startSpeed, fullSpeed, speed));
        }

        private void Emit(Vector3 eye, Vector3 direction, float speed, float strength) {
            Vector3 side = Vector3.Cross(direction, Mathf.Abs(direction.y) < 0.95f ? Vector3.up : Vector3.right).normalized;
            side = Quaternion.AngleAxis(UnityEngine.Random.Range(0f, 360f), direction) * side;
            Vector2 ahead = _configuration.AheadMeters;
            Vector2 off = _configuration.SideMeters;
            Vector3 position = eye + direction * UnityEngine.Random.Range(ahead.x, ahead.y)
                               + side * UnityEngine.Random.Range(off.x, off.y);
            var line = new ParticleSystem.EmitParams {
                position = position,
                velocity = -direction * (speed * _configuration.BackSpeedShare),
                startLifetime = _configuration.Lifetime,
                startSize = _configuration.Width,
                startColor = new Color(1f, 1f, 1f, _configuration.Opacity * strength),
                applyShapeToPosition = false
            };
            _lines.Emit(line, 1);
        }

        private void EnsureLines() {
            if (_lines != null)
                return;

            _lines = Object.Instantiate(_configuration.Prefab);
            Object.DontDestroyOnLoad(_lines.gameObject);
        }

        private static Vector3 CarrierVelocity(IMovableBody body) {
            ICarrier carrier = body.Rider?.Carrier;
            if (carrier == null)
                return Vector3.zero;

            return CarrierMotion.PointVelocity(carrier.PoseBefore, carrier.PoseNow, body.Position, Time.fixedDeltaTime);
        }
    }
}
