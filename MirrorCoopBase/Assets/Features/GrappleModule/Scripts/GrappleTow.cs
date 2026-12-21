using Features.CameraModule.Contracts;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Drift;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // Hauling in open space, on the owner's peer, each physics step: with the rope taut on a loose body the move keys
    // pull at it with real strength, much harder than they push a player who only drifts. The rope passes the pull on
    // (GrapplePull), so the pulls of several players on one body add up, and two pulling opposite ways cancel out.
    // A client tells the server how hard its rope pulls while it hauls: the server sees the client's body late, as if it had
    // not run ahead of the load yet, and would find the rope almost slack.
    public sealed class GrappleTow : NetworkBehaviour {
        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private CharacterDrift _drift;
        [SerializeField] private GrapplePull _pull;

        private GrappleConfiguration _configuration;
        private CharacterInputBuffer _input;
        private ILocalViewDirectionSource _view;
        private float _nextSendTime;
        private float _reportedPull;
        private float _reportEndTime;

        // The local player adrift holds a load on a taut rope: the move keys haul it.
        public bool CanTow => TryGetLoadDirection(out _);

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration, CharacterInputBuffer input,
            ILocalViewDirectionSource view) {
            _configuration = configuration;
            _input = input;
            _view = view;
        }

        private void FixedUpdate() {
            if (_configuration == null || _input.IsBlocked || TryGetLoadDirection(out Vector3 toLoad) == false)
                return;

            Vector2 stick = _input.MoveStick;
            Vector3 keys = _view.Forward * stick.y + _view.Right * stick.x;
            _grapple.Body.AddAcceleration(GrappleTowPush.Acceleration(keys, -toLoad, _grapple.Body.Velocity,
                _configuration.TowAcceleration, _configuration.TowMaxSpeed, Time.fixedDeltaTime));
            if (isServer == false && stick != Vector2.zero && Time.time >= _nextSendTime) {
                _nextSendTime = Time.time + _configuration.HaulSendSeconds;
                CmdReportPull(_pull.Tension);
            }
        }

        // Server: how hard the hauling client's rope pulls by its own word, newtons, while that word is fresh.
        public bool TryGetReportedPull(out float pull) {
            pull = _reportedPull;
            return isServer && Time.time < _reportEndTime;
        }

        [Command(channel = Channels.Unreliable)]
        private void CmdReportPull(float pull) {
            if (float.IsFinite(pull) == false)
                return;

            _reportedPull = Mathf.Clamp(pull, 0f, _movable.DrivenBody.Mass * _configuration.MaxAcceleration);
            _reportEndTime = Time.time + _configuration.HaulReportSeconds;
        }

        private bool TryGetLoadDirection(out Vector3 toLoad) {
            toLoad = default;
            if (_grapple.isOwned == false || _drift.IsDrifting == false || _movable.IsKnockedDown
                || _grapple.Anchor.IsPlanted || _grapple.IsPulling == false || _grapple.Body.IsKinematic
                || _grapple.TryGetAnchorPoint(out Vector3 point, out NetworkIdentity target) == false
                || GrapplePull.FindLooseBody(target) == null)
                return false;

            Vector3 toAnchor = point - _grapple.Origin;
            float distance = toAnchor.magnitude;
            if (distance <= Mathf.Epsilon || distance < _grapple.LengthNow(target) - _configuration.TowSlack)
                return false;

            toLoad = toAnchor / distance;
            return true;
        }
    }
}
