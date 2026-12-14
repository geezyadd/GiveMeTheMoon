using Features.CameraModule.Scripts.Models;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.CharacterMovableModule.Scripts.Body;
using Features.FloatingControllerModule;
using UnityEngine;

namespace Features.CameraModule.Scripts.ViewMotion {
    // The local player's first-person view motion for this frame: strafe tilt, idle breathing, head bob and look
    // inertia, each worked out on its own and summed; the breathing fades as the bob grows. The look rig adds it on top
    // of the mouse look, so the look, the body and the network never see it. It is on only in the player's own
    // first-person view and fades in and out with it.
    public sealed class CameraViewMotion {
        private readonly FirstPersonViewMotionConfiguration _configuration;
        private readonly GameCameraModel _gameCameraModel;
        private readonly CharacterMovableModel _characterMovableModel;
        private readonly FreeCameraModel _freeCameraModel;
        private readonly StrafeTilt _strafeTilt;
        private readonly IdleBreathing _idleBreathing;
        private readonly HeadBob _headBob;
        private readonly LookInertia _lookInertia;
        private float _viewWeight;

        public CameraViewMotion(
            FirstPersonViewMotionConfiguration configuration,
            GameCameraModel gameCameraModel,
            CharacterMovableModel characterMovableModel,
            FreeCameraModel freeCameraModel) {
            _configuration = configuration;
            _gameCameraModel = gameCameraModel;
            _characterMovableModel = characterMovableModel;
            _freeCameraModel = freeCameraModel;
            _strafeTilt = new StrafeTilt(configuration);
            _idleBreathing = new IdleBreathing(configuration);
            _headBob = new HeadBob(configuration);
            _lookInertia = new LookInertia(configuration);
        }

        public CameraViewMotionPose Advance(CameraLookRig rig, float deltaTime) {
            // TEMP (testing): all view motion is off: no tilt, bob, breathing or look inertia. Remove to bring it back.
            return CameraViewMotionPose.None;

            CharacterMovableBase movable = _characterMovableModel.LocalMovable;
            bool isOn = IsOwnFirstPersonView(rig, movable);
            _viewWeight = Mathf.MoveTowards(_viewWeight, isOn ? 1f : 0f, deltaTime / _configuration.ViewFadeSeconds);
            if (isOn == false)
                _lookInertia.Forget();

            if (_viewWeight <= 0f || movable == null || rig.Anchor == null) {
                _viewWeight = 0f;
                _strafeTilt.Reset();
                _headBob.Reset();
                return CameraViewMotionPose.None;
            }

            ReadMotion(rig, movable, out float sidewaysSpeed, out float planarSpeed);
            CameraViewMotionPose tilt = _strafeTilt.Advance(sidewaysSpeed, deltaTime);
            CameraViewMotionPose bob = _headBob.Advance(planarSpeed, movable.IsSupported, deltaTime);
            CameraViewMotionPose breath = _idleBreathing.Advance(deltaTime) * (1f - _headBob.Weight);
            CameraViewMotionPose inertia = isOn ? _lookInertia.Advance(rig.Yaw, rig.Pitch, deltaTime) : CameraViewMotionPose.None;
            return (tilt + bob + breath + inertia) * _viewWeight;
        }

        private bool IsOwnFirstPersonView(CameraLookRig rig, CharacterMovableBase movable) =>
            rig != null && movable != null && _gameCameraModel.Follow != null
            && _gameCameraModel.ActiveId == CameraIds.FPCamera
            && ReferenceEquals(_gameCameraModel.FixedViewEye, null)
            && _gameCameraModel.IsShipView == false
            && _freeCameraModel.IsActive == false;

        // The body's own speed along the ground and along the view's right axis (the look's yaw on the eye it rides).
        // Between physics steps a rider's velocity holds its carrier's carry too: that part is taken off, so standing
        // on a flying ship is standing still, only walking on it counts.
        private static void ReadMotion(CameraLookRig rig, CharacterMovableBase movable,
            out float sidewaysSpeed, out float planarSpeed) {
            IMovableBody body = movable.DrivenBody;
            Vector3 velocity = Vector3.ProjectOnPlane(body.Velocity - CarrierVelocity(body), Vector3.up);
            Vector3 right = rig.Anchor.rotation * Quaternion.Euler(0f, rig.Yaw, 0f) * Vector3.right;
            right = Vector3.ProjectOnPlane(right, Vector3.up).normalized;
            sidewaysSpeed = Vector3.Dot(velocity, right);
            planarSpeed = velocity.magnitude;
        }

        private static Vector3 CarrierVelocity(IMovableBody body) {
            ICarrier carrier = body.Rider?.Carrier;
            if (carrier == null)
                return Vector3.zero;

            return CarrierMotion.PointVelocity(carrier.PoseBefore, carrier.PoseNow, body.Position, Time.fixedDeltaTime);
        }
    }
}
