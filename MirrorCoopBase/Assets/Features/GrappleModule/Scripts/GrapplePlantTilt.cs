using Features.CameraModule.Scripts.Models;
using Features.CharacterMovableModule.Scripts;
using Features.PlayerAnimationModule;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // Every frame on every peer: a player whose feet are planted on a rock turns feet to it (GrapplePlantTurn), and back
    // upright once the rope lets go; the pose itself flies in head first and flips feet to the rock just before the landing
    // (SurfaceStance.IsFlyingIn). It sets the movement's SurfaceStance, which the pose, the eye and the look read,
    // and, for the local player when Plant Turns View is on, or from the first step on the rock with Walk Turns View, turns the view the same way (CameraTiltModel; off, the view
    // stays level while the body stands on the rock's side), eased and slower than the body
    // (GrapplePlantTurn.EasedStep, Plant View Turn Seconds), so sticking to a rock and letting go never jerk the view.
    public sealed class GrapplePlantTilt : MonoBehaviour {
        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private GrapplePlantCollision _collision;
        [SerializeField] private GrappleRockWalk _walk;

        private readonly RockSomersault _somersault = new();

        private GrappleConfiguration _configuration;
        private PlayerAnimationConfiguration _animationConfiguration;
        private CameraTiltModel _cameraTiltModel;
        private Quaternion _tilt = Quaternion.identity;
        private Quaternion _viewTilt = Quaternion.identity;
        private float _viewTurnSpeed;
        // It stands on the rock, or hops off it and the rope to the next one does not pull yet.
        private bool _isOnRockOrOver;
        // The hook whose flight has come to its landing: it does not go back to flying in.
        private double _landingPullTime = double.NaN;

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration, CameraTiltModel cameraTiltModel,
            PlayerAnimationConfiguration animationConfiguration) {
            _configuration = configuration;
            _animationConfiguration = animationConfiguration;
            _cameraTiltModel = cameraTiltModel;
        }

        private void OnDisable() {
            _tilt = Quaternion.identity;
            _viewTilt = Quaternion.identity;
            _viewTurnSpeed = 0f;
            _isOnRockOrOver = false;
            _movable.SurfaceStance.Clear();
            if (_grapple.isOwned && _cameraTiltModel != null)
                _cameraTiltModel.Tilt = Quaternion.identity;
        }

        private void Update() {
            if (_configuration == null)
                return;

            bool isPlanted = _grapple.TryGetPlant(out _, out Vector3 normal);
            bool isPushingOff = isPlanted == false && _isOnRockOrOver && _grapple.IsWaitingToPull;
            _isOnRockOrOver = isPushingOff || (isPlanted && _collision.IsStanding);
            if (isPushingOff == false)
                _tilt = GrapplePlantTurn.Step(_tilt, isPlanted, normal,
                isPlanted && IsHopping() ? _configuration.RockHopTurnSeconds : _configuration.PlantTurnSeconds, Time.deltaTime);
            if (isPlanted == false && Quaternion.Angle(_tilt, Quaternion.identity) < 0.1f)
                _tilt = Quaternion.identity;

            _movable.SurfaceStance.Set(isPlanted || isPushingOff, isPlanted && _collision.IsStanding, _tilt);
            _movable.SurfaceStance.IsPushingOff = isPushingOff;
            _movable.SurfaceStance.SetFlyingIn(isPlanted && IsFlyingIn(), _configuration.PlantPoseTurnSeconds);
            if (_grapple.isOwned == false)
                return;

            bool turnsView = isPlanted
                             && (_configuration.PlantTurnsView || (_configuration.WalkTurnsView && _walk.HasWalked));
            _viewTilt = GrapplePlantTurn.EasedStep(_viewTilt, turnsView, normal, ref _viewTurnSpeed,
                _configuration.PlantViewTurnSeconds, Time.deltaTime);
            _cameraTiltModel.Tilt = _viewTilt;
        }

        // By physics steps, as the pose is sampled.
        private void FixedUpdate() {
            if (_configuration == null)
                return;

            SurfaceStance stance = _movable.SurfaceStance;
            var flight = new RockSomersault.Flight(_grapple.TryGetPlant(out Vector3 point, out Vector3 normal), _collision.IsStanding,
                _grapple.Anchor.PullTime, _grapple.FlightSecondsLeft, _movable.ShownLookYaw, stance.Walk.magnitude);
            if (flight.IsPlanted)
                _grapple.FlightPlan.Step(flight.PullTime, flight.SecondsLeft, _configuration, _animationConfiguration.FlightPoseChance,
                    _grapple.TryGetRock(out RockGround rock) && rock.Top != null);
            // Taken by the pose when a hop begins.
            stance.Landing.HopDirection = flight.IsPlanted && _grapple.Body != null
                ? (point + normal * _configuration.PlantStandHeight - _grapple.Body.Position).normalized
                : Vector3.zero;
            _somersault.Step(stance.Landing, flight, _grapple.FlightPlan, _configuration, Time.fixedDeltaTime);
        }

        private bool IsHopping() =>
            _grapple.FlightPlan.IsHopOf(_grapple.Anchor.PullTime) && _collision.IsStanding == false;

        // Far from the rock the body flies head first; its feet come to the rock only just before it lands.
        private bool IsFlyingIn() {
            double pullTime = _grapple.Anchor.PullTime;
            if (pullTime.Equals(_landingPullTime))
                return false;

            // In a hop the feet are turned to the rock from the start.
            if (IsHopping() == false && _collision.IsStanding == false && _grapple.FlightSecondsLeft > _configuration.PlantLandingTurnSeconds)
                return true;

            _landingPullTime = pullTime;
            return false;
        }
    }
}
