using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts.Models;
using UnityEngine;

namespace Features.PlaneModule {
    // The pilot's own screen while they fly: the far view of the plane, which the mouse turns and the plane goes after, and
    // the rope, the abilities and the attacks off. It begins looking where the player looked.
    public sealed class LocalPlaneView {
        private readonly IGameCameraService _cameras;
        private readonly PlayerActionLockModel _actionLock;

        private float _startYaw;
        private PlaneViewLean _lean;

        public Transform Eye => _cameras.OutputCamera.transform;
        // Without the lean: the plane goes after where the mouse turned the view.
        public Quaternion Rotation => _cameras.OutputCamera.transform.rotation * Quaternion.Euler(0f, 0f, -_lean.Degrees);

        // How far the view has turned around the up axis since the player got in, degrees.
        public float TurnedYaw => Mathf.DeltaAngle(_startYaw, _cameras.OutputCamera.transform.eulerAngles.y);

        public LocalPlaneView(IGameCameraService cameras, PlayerActionLockModel actionLock) {
            _cameras = cameras;
            _actionLock = actionLock;
        }

        public void Begin(PlaneVehicle vehicle, PlaneConfiguration configuration) {
            Vector3 look = _cameras.OutputCamera.transform.eulerAngles;
            _startYaw = look.y;
            vehicle.HoldViewLevel(_startYaw);
            vehicle.LevelPoints();
            _cameras.BeginShipView(vehicle.ViewAnchor, new Vector3(0f, configuration.ViewHeight, -configuration.ViewDistance),
                Mathf.DeltaAngle(0f, look.x), true);
            _actionLock.Request(this);
            _lean = new PlaneViewLean(configuration.ViewLean);
        }

        public void Lean(float rollSide, float bank) {
            _lean.Step(rollSide, bank, Time.deltaTime);
            _cameras.RollShipView(_lean.Degrees);
        }

        public void End() {
            _cameras.EndShipView();
            _actionLock.Release(this);
        }
    }
}
