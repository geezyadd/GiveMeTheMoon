using Features.CameraModule.Scripts.Models;
using Features.CharacterMovableModule.Scripts;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // Every frame on every peer: a player whose feet are planted on a rock turns feet to it (GrapplePlantTurn), and back
    // upright once the rope lets go. It sets the movement's SurfaceStance, which the pose, the eye and the look read,
    // and, for the local player when Plant Turns View is on, or from the first step on the rock with Walk Turns View, turns the view the same way (CameraTiltModel; off, the view
    // stays level while the body stands on the rock's side), eased and slower than the body
    // (GrapplePlantTurn.EasedStep, Plant View Turn Seconds), so sticking to a rock and letting go never jerk the view.
    public sealed class GrapplePlantTilt : MonoBehaviour {
        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private GrapplePlantCollision _collision;
        [SerializeField] private GrappleRockWalk _walk;

        private GrappleConfiguration _configuration;
        private CameraTiltModel _cameraTiltModel;
        private Quaternion _tilt = Quaternion.identity;
        private Quaternion _viewTilt = Quaternion.identity;
        private float _viewTurnSpeed;

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration, CameraTiltModel cameraTiltModel) {
            _configuration = configuration;
            _cameraTiltModel = cameraTiltModel;
        }

        private void OnDisable() {
            _tilt = Quaternion.identity;
            _viewTilt = Quaternion.identity;
            _viewTurnSpeed = 0f;
            _movable.SurfaceStance.Clear();
            if (_grapple.isOwned && _cameraTiltModel != null)
                _cameraTiltModel.Tilt = Quaternion.identity;
        }

        private void Update() {
            if (_configuration == null)
                return;

            bool isPlanted = _grapple.TryGetPlant(out _, out Vector3 normal);
            _tilt = GrapplePlantTurn.Step(_tilt, isPlanted, normal, _configuration.PlantTurnSeconds, Time.deltaTime);
            if (isPlanted == false && Quaternion.Angle(_tilt, Quaternion.identity) < 0.1f)
                _tilt = Quaternion.identity;

            _movable.SurfaceStance.Set(isPlanted, isPlanted && _collision.IsStanding, _tilt);
            if (_grapple.isOwned == false)
                return;

            bool turnsView = isPlanted
                             && (_configuration.PlantTurnsView || (_configuration.WalkTurnsView && _walk.HasWalked));
            _viewTilt = GrapplePlantTurn.EasedStep(_viewTilt, turnsView, normal, ref _viewTurnSpeed,
                _configuration.PlantViewTurnSeconds, Time.deltaTime);
            _cameraTiltModel.Tilt = _viewTilt;
        }
    }
}
