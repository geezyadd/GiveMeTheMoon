using System;
using Features.CharacterMovableModule.Scripts;
using Features.GrappleModule;
using Features.PlayerLifeModule.Scripts;
using Features.PlayerReplicaModule;
using Features.ShipModule.Scripts.Overboard;
using UnityEngine;

namespace Features.RunLogModule {
    // Whether a player's body is as it should be on this peer, every frame: the capsule (what the shop, the air and the
    // platforms look at) is where the visible body is, there is gravity over a floor, the walk keys move the body, the
    // rope does not outlive a death or a move by the server. What is not goes to the log as a problem.
    public sealed class RunLogBodyChecks : IDisposable {
        // The capsule's centre and the hips are 0.4 m apart at rest.
        private const float SPLIT_METERS = 1f;
        private const float SPLIT_SECONDS = 0.5f;
        // A drift ends over a floor after a second.
        private const float WEIGHTLESS_SECONDS = 2.5f;
        private const float STUCK_SECONDS = 4f;
        private const float STUCK_METERS = 0.5f;
        private const float LEAST_WALK_WISH = 0.5f;
        private const float ROPE_SECONDS = 1f;

        private readonly RunLog _log;
        private readonly PlayerLifeBody _body;
        private readonly CharacterMovableBase _movable;
        private readonly PlayerGrapple _grapple;
        private readonly BodyStateChannel _channel;
        private readonly OverboardAreas _areas;
        private readonly IShipOverboardQuery _overboard;

        private RunLogCondition _split;
        private RunLogCondition _weightless;
        private RunLogCondition _stuck;
        private RunLogCondition _rope;
        private Vector3 _stuckFrom;
        // The hook the player had when the server moved them, by its pull time; NaN when there was none.
        private double _movedHook = double.NaN;

        public RunLogBodyChecks(RunLog log, PlayerLifeBody body, OverboardAreas areas, IShipOverboardQuery overboard) {
            _log = log;
            _body = body;
            _areas = areas;
            _overboard = overboard;
            _movable = body.GetComponent<CharacterMovableBase>();
            _grapple = body.GetComponent<PlayerGrapple>();
            _channel = body.GetComponent<BodyStateChannel>();
            _channel.OnPlaced += OnPlaced;
            // On the server the watch begins with the run, right when everyone is put in their places; a client may
            // begin it in the middle of someone's flight.
            if (body.isServer)
                OnPlaced(0);
        }

        private Vector3 Capsule => _body.transform.position;
        private Vector3 Visible => _movable.DrivenBody.Position;

        public void Dispose() {
            if (_channel != null)
                _channel.OnPlaced -= OnPlaced;
        }

        public void Step(float deltaTime) {
            bool isAlive = _body.LifeState == PlayerLifeState.Alive;
            CheckSplit(isAlive, deltaTime);
            CheckWeightless(isAlive, deltaTime);
            CheckStuck(isAlive, deltaTime);
            CheckRope(isAlive, deltaTime);
        }

        private void OnPlaced(byte placeCount) =>
            _movedHook = _grapple.Anchor.IsHooked ? _grapple.Anchor.PullTime : double.NaN;

        private void CheckSplit(bool isAlive, float deltaTime) {
            float meters = Vector3.Distance(Capsule, Visible);
            bool isSplit = isAlive && _movable.IsHeld == false && meters > SPLIT_METERS;
            if (HasBegun(ref _split, "body_split", isSplit, deltaTime, SPLIT_SECONDS))
                _log.Problem("body_split", _body.Key, $"meters={meters:0.0} body={Text(Visible)} capsule={Text(Capsule)}");
        }

        private void CheckWeightless(bool isAlive, float deltaTime) {
            string why = _movable.IsFlipping ? "somersault"
                : _movable.IsLaunched ? "rope_launch"
                : _movable.IsDrifting || _overboard.IsOverboard(_body.netIdentity) ? "drift"
                : null;
            bool isWrong = isAlive && why != null && _movable.IsHeld == false && _movable.SurfaceStance.IsActive == false
                           && _areas.IsOverFloor(Visible);
            if (HasBegun(ref _weightless, "weightless_over_floor", isWrong, deltaTime, WEIGHTLESS_SECONDS))
                _log.Problem("weightless_over_floor", _body.Key, $"why={why} hooked={_grapple.Anchor.IsHooked} body={Text(Visible)} capsule={Text(Capsule)} speed={_movable.DrivenBody.Velocity.magnitude:0.0}");
        }

        private void CheckStuck(bool isAlive, float deltaTime) {
            bool isWalking = isAlive && _movable.IsHeld == false && _movable.IsKnockedDown == false
                             && _movable.IsDrifting == false && _movable.SurfaceStance.IsActive == false
                             && _grapple.Anchor.IsHooked == false && _movable.ActiveControls != null
                             && _movable.ActiveControls.ReadWish().magnitude > LEAST_WALK_WISH;
            bool isStanding = isWalking && Vector3.Distance(Visible, _stuckFrom) <= STUCK_METERS;
            if (isStanding == false)
                _stuckFrom = Visible;

            if (HasBegun(ref _stuck, "stuck", isStanding, deltaTime, STUCK_SECONDS))
                _log.Problem("stuck", _body.Key, $"supported={_movable.IsSupported} launched={_movable.IsLaunched} flipping={_movable.IsFlipping} kinematic={_movable.DrivenBody.IsKinematic} body={Text(Visible)}");
        }

        private void CheckRope(bool isAlive, float deltaTime) {
            GrappleAnchor anchor = _grapple.Anchor;
            bool isKept = anchor.IsHooked && (isAlive == false || anchor.PullTime.Equals(_movedHook));
            if (HasBegun(ref _rope, "rope_kept", isKept, deltaTime, ROPE_SECONDS))
                _log.Problem("rope_kept", _body.Key, $"after={(isAlive ? "move" : "death")} planted={anchor.IsPlanted}");
        }

        // True when the problem has just lasted long enough to be told; its end is written here.
        private bool HasBegun(ref RunLogCondition condition, string kind, bool holds, float deltaTime, float afterSeconds) {
            RunLogConditionChange change = condition.Step(holds, deltaTime, afterSeconds);
            if (change == RunLogConditionChange.Ended)
                _log.Write("problem_over", _body.Key, $"kind={kind} seconds={condition.Seconds:0.0}");

            return change == RunLogConditionChange.Began;
        }

        private static string Text(Vector3 point) =>
            FormattableString.Invariant($"{point.x:0.0}/{point.y:0.0}/{point.z:0.0}");
    }
}
