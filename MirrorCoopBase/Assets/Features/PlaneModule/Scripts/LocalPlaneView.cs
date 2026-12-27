using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts.Models;
using UnityEngine;

namespace Features.PlaneModule {
    // The pilot's own screen while they fly: the far view of the plane, which the mouse turns and the plane goes after, and
    // the rope, the abilities and the attacks off. It begins looking where the player looked, and
    // the player goes on looking where it looked.
    public sealed class LocalPlaneView {
        private readonly IGameCameraService _cameras;
        private readonly PlayerActionLockModel _actionLock;
        private readonly CameraLookLockModel _lookLock;

        private PlaneViewLean _lean;
        private float _exitBlendSeconds;
        // How the camera sits at the plane's view anchor: turned by the look, then this far off.
        private Vector3 _eyeOffset;
        private Quaternion _fixedLook = Quaternion.identity;
        private PlaneExitShot _exitShot;
        private PlaneJumpShot _jumpShot;
        private float _exitSettleSeconds;
        // Last frame of the shot: where the camera and the player were and how the plane was turned and spun.
        private Pose _shotEye;
        private Vector3 _shotPlayer;
        private Quaternion _planeRotation;
        private Vector3 _spinAxis;
        private float _spinDegrees;

        public bool IsOn { get; private set; }
        // The view turns with the plane and not with the mouse.
        public bool IsFixed { get; private set; }

        public bool IsExitShotOver => _jumpShot != null && _jumpShot.IsLevel;

        public Transform Eye => _cameras.OutputCamera.transform;
        // Without the lean: the plane goes after where the mouse turned the view.
        public Quaternion Rotation => _cameras.OutputCamera.transform.rotation * Quaternion.Euler(0f, 0f, -_lean.Degrees);

        public LocalPlaneView(IGameCameraService cameras, PlayerActionLockModel actionLock, CameraLookLockModel lookLock) {
            _lookLock = lookLock;
            _cameras = cameras;
            _actionLock = actionLock;
        }

        public void Begin(PlaneVehicle vehicle, PlaneConfiguration configuration) {
            Vector3 look = _cameras.OutputCamera.transform.eulerAngles;
            IsOn = true;
            _exitBlendSeconds = configuration.Boarding.ExitViewBlendSeconds;
            vehicle.HoldViewLevel(look.y);
            vehicle.LevelView();
            _eyeOffset = new Vector3(0f, configuration.ViewHeight, -configuration.ViewDistance);
            _cameras.BeginShipView(vehicle.ViewAnchor, _eyeOffset,
                Mathf.DeltaAngle(0f, look.x), true, configuration.Boarding.ViewBlendSeconds);
            _actionLock.Request(this);
            _lean = new PlaneViewLean(configuration.ViewLean);
        }

        // The plane spins and nobody steers it: the view gets right behind it and stays there, so on the screen the plane is
        // still and all the rest goes round.
        public void FixTo(PlaneVehicle vehicle, float seconds) {
            IsFixed = true;
            _lookLock.Request(this);
            _fixedLook = Quaternion.Inverse(vehicle.ViewAnchor.rotation) * Rotation;
            vehicle.TurnViewWithPlane(Quaternion.Inverse(_fixedLook), seconds);
        }

        // The pilot climbs out of the spinning plane: the fixed view goes over to a shot of that.
        public void BeginExitShot(PlaneVehicle vehicle, PlaneDamageSettings settings) {
            Transform plane = vehicle.transform;
            Quaternion toPlane = Quaternion.Inverse(plane.rotation);
            Quaternion eye = vehicle.ViewAnchor.rotation * _fixedLook;
            Vector3 eyePosition = vehicle.ViewAnchor.position + eye * _eyeOffset;
            _planeRotation = plane.rotation;
            _exitSettleSeconds = settings.ExitShotSettleSeconds;
            _jumpShot = null;
            _exitShot = new PlaneExitShot(settings, new Pose(toPlane * (eyePosition - plane.position), toPlane * eye),
                toPlane * (vehicle.Seat.position - plane.position));
        }

        // Every frame, after the plane and the player have moved.
        public void StepExitShot(PlaneVehicle vehicle, Vector3 player, bool isOffPlane) {
            if (isOffPlane && _jumpShot == null)
                _jumpShot = new PlaneJumpShot(_shotEye, _shotPlayer, _spinAxis, _spinDegrees, _exitSettleSeconds);

            _shotEye = _jumpShot?.Step(player, Time.deltaTime) ?? FollowPlane(vehicle.transform);
            _shotPlayer = player;
            vehicle.ViewAnchor.SetPositionAndRotation(_shotEye.position - _shotEye.rotation * _eyeOffset,
                _shotEye.rotation * Quaternion.Inverse(_fixedLook));
        }

        private Pose FollowPlane(Transform plane) {
            (plane.rotation * Quaternion.Inverse(_planeRotation)).ToAngleAxis(out float degrees, out _spinAxis);
            _spinDegrees = Time.deltaTime > 0f ? Mathf.DeltaAngle(0f, degrees) / Time.deltaTime : 0f;
            _planeRotation = plane.rotation;
            Pose eye = _exitShot.Step(Time.deltaTime);
            return new Pose(plane.position + plane.rotation * eye.position, plane.rotation * eye.rotation);
        }

        public void Lean(float rollSide, float bank) {
            _lean.Step(rollSide, bank, Time.deltaTime);
            _cameras.RollShipView(_lean.Degrees);
        }

        public void End() {
            IsOn = false;
            IsFixed = false;
            _lookLock.Release(this);
            _cameras.EndShipView(_exitBlendSeconds);
            _actionLock.Release(this);
        }
    }
}
