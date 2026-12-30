using System;
using Features.CameraModule.Scripts.Services;
using UnityEngine;

namespace Features.CameraModule.Scripts {
    // Something in the world holds the player's look on a point: the view turns there softly and the mouse does nothing
    // meanwhile. The look stays where it is once let go. One owner at a time, the last one wins.
    public sealed class CameraLookTarget {
        private const float TURN_SECONDS = 0.25f;

        private readonly IGameCameraService _gameCameraService;
        private object _owner;
        private Vector3 _point;
        private float _yawVelocity;
        private float _pitchVelocity;

        public CameraLookTarget(IGameCameraService gameCameraService) =>
            _gameCameraService = gameCameraService;

        public bool IsOn => _owner != null;

        public void Begin(object owner, Vector3 point) {
            _owner = owner ?? throw new ArgumentNullException(nameof(owner));
            _point = point;
            _yawVelocity = 0f;
            _pitchVelocity = 0f;
        }

        // Nothing for an owner that does not hold it.
        public void End(object owner) {
            if (_owner == owner)
                _owner = null;
        }

        // The camera stands aside from the player and moves as the look turns, so the way to the point is taken anew every frame.
        public void Turn(Transform anchor, ref float yaw, ref float pitch) {
            Camera camera = _gameCameraService.OutputCamera;
            Vector3 eye = camera != null ? camera.transform.position : anchor.position;
            float wantedYaw = yaw;
            float wantedPitch = pitch;
            PlayerLookToward.Find(Quaternion.Inverse(anchor.rotation) * (_point - eye), ref wantedYaw, ref wantedPitch);
            yaw = Mathf.SmoothDampAngle(yaw, wantedYaw, ref _yawVelocity, TURN_SECONDS);
            pitch = Mathf.SmoothDamp(pitch, wantedPitch, ref _pitchVelocity, TURN_SECONDS);
        }
    }
}
