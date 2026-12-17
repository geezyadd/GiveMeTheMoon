using Features.CameraModule.Scripts.Models;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Body;
using Features.CharacterMovableModule.Scripts.Models;
using Features.FloatingControllerModule;
using UnityEngine;
using Zenject;

namespace Features.CameraModule.Scripts {
    // Every frame: the faster the local player's body moves (its own speed, a carrier's carry taken off), the wider the
    // view, from the catalog's start speed up to its full speed; it widens quickly and narrows back slowly. Only the
    // player's own view; nothing goes over the network.
    public sealed class CameraSpeedWidening : ILateTickable {
        private readonly CameraCatalog _catalog;
        private readonly CameraFieldOfViewModel _fieldOfViewModel;
        private readonly CharacterMovableModel _characterMovableModel;
        private float _widening;

        public CameraSpeedWidening(CameraCatalog catalog, CameraFieldOfViewModel fieldOfViewModel,
            CharacterMovableModel characterMovableModel) {
            _catalog = catalog;
            _fieldOfViewModel = fieldOfViewModel;
            _characterMovableModel = characterMovableModel;
        }

        public void LateTick() {
            float target = TargetWidening();
            float seconds = target > _widening ? _catalog.SpeedWideningRiseSeconds : _catalog.SpeedWideningFallSeconds;
            _widening = Mathf.Lerp(_widening, target, 1f - Mathf.Exp(-Time.deltaTime / seconds));
            _fieldOfViewModel.SpeedWidening = _widening;
        }

        public static float Widening(float speed, float startSpeed, float fullSpeed, float degrees) {
            if (fullSpeed <= startSpeed)
                return speed >= fullSpeed ? degrees : 0f;

            return degrees * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(startSpeed, fullSpeed, speed));
        }

        private float TargetWidening() {
            CharacterMovableBase movable = _characterMovableModel.LocalMovable;
            IMovableBody body = movable != null ? movable.DrivenBody : null;
            if (body == null)
                return 0f;

            float speed = (body.Velocity - CarrierVelocity(body)).magnitude;
            return Widening(speed, _catalog.SpeedWideningStartSpeed, _catalog.SpeedWideningFullSpeed,
                _catalog.SpeedWideningDegrees);
        }

        private static Vector3 CarrierVelocity(IMovableBody body) {
            ICarrier carrier = body.Rider?.Carrier;
            if (carrier == null)
                return Vector3.zero;

            return CarrierMotion.PointVelocity(carrier.PoseBefore, carrier.PoseNow, body.Position, Time.fixedDeltaTime);
        }
    }
}
