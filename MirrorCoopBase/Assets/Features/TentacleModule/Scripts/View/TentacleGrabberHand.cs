using System;
using Features.TentacleModule.Contracts;
using Features.TentacleModule.Scripts.Core;
using UnityEngine;

namespace Features.TentacleModule.Scripts.View {
    // The grabber tentacle's own part (on the Tentacle_Grabber variant of the base prefab), on every peer: it comes out
    // of the void, its tip chases a player's middle and, once close enough, catches them (they go limp and hang on the
    // tip; only the peer that simulates their body moves it), then lifts them above the void. What next is the mode:
    // Throw (the lobby stand) winds up and throws them onto a point; HoldUntilKnockedOff (the game) keeps them until
    // whoever runs it lets go (a slap, guns: LetGo). A player it never reaches in time is given up.
    // The throw is a swing on an arc around the root in the upright plane through the throw point: a slow wind-up back
    // over the void, away from the throw, then a whip forward that speeds up; the player is let go partway through it,
    // the tentacle follows through and only then sinks away. While it winds up and swings the tip is pulled harder onto
    // the grip, so it keeps up with the arc instead of trailing it.
    [DefaultExecutionOrder(-210)]
    public sealed class TentacleGrabberHand : MonoBehaviour {
        private enum Phase {
            Reaching,
            Lifting,
            Holding,
            WindingUp,
            Swinging,
            FollowingThrough,
            Done
        }

        [SerializeField] private TentacleBody _body;
        [SerializeField] private TentacleGrabberMode _mode = TentacleGrabberMode.Throw;
        [Tooltip("The tip catches the player once it is this close to their middle, metres.")]
        [SerializeField, Min(0.05f)] private float _catchMeters = 0.9f;
        [Tooltip("Seconds from the spawn before a player it has not caught is given up.")]
        [SerializeField, Min(0.1f)] private float _giveUpSeconds = 2.5f;
        [Tooltip("Caught, the player is held and swung this far from the root, as a share of the chain's length. Much closer and the chain has more length than it needs: the reach folds it into sharp kinks and its skin flattens at them.")]
        [SerializeField, Range(0.5f, 1f)] private float _holdReachShare = 0.85f;
        [Tooltip("Caught, the player is lifted to this angle from straight up above the void, degrees, toward where they were caught.")]
        [SerializeField, Range(0f, 90f)] private float _liftOutDegrees = 12f;
        [SerializeField, Min(0.05f)] private float _liftSeconds = 0.6f;
        [Tooltip("Throw: seconds it holds the player up before it winds up.")]
        [SerializeField, Min(0f)] private float _holdBeforeThrowSeconds = 0.4f;
        [Tooltip("Throw: how far back it winds up, degrees from straight up away from the throw, and in how many seconds (slow: the anticipation).")]
        [SerializeField, Range(0f, 120f)] private float _windUpDegrees = 35f;
        [SerializeField, Min(0.05f)] private float _windUpSeconds = 0.6f;
        [Tooltip("Throw: the swing ends this far forward, degrees from straight up toward the throw, and takes this many seconds (speeding up all the way).")]
        [SerializeField, Range(0f, 120f)] private float _swingEndDegrees = 75f;
        [SerializeField, Min(0.05f)] private float _swingSeconds = 0.4f;
        [Tooltip("Throw: the player is let go once they (not the tip: they trail it) pass this angle on the swing, degrees from straight up toward the throw.")]
        [SerializeField, Range(-60f, 120f)] private float _releaseDegrees = 35f;
        [Tooltip("Throw: seconds it stays at the swing's end after it, before it sinks away.")]
        [SerializeField, Min(0f)] private float _followThroughSeconds = 0.3f;
        [Tooltip("Throw: while it winds up and swings, the tip is pulled onto the grip this many times harder than usual.")]
        [SerializeField, Min(1f)] private float _swingPullScale = 3f;
        [Tooltip("Throw: the player flies in an arc onto the throw point that tops out this high above the higher of where they are let go and the throw point, metres.")]
        [SerializeField, Min(0.1f)] private float _throwApexMeters = 2f;

        private ITentacleCatchable _victim;
        private Phase _phase;
        private bool _isCaught;
        private float _age;
        private float _phaseAge;
        private float _goneSeconds;
        private Vector3 _from;
        private Vector3 _liftPoint;
        private Vector3 _throwTo;
        private Vector3 _arcForward;
        private Vector3 _arcSide;
        private float _arcRadius;
        private float _liftAngle;
        private float _holdRadius;

        public TentacleBody Body => _body;
        public TentacleGrabberMode Mode => _mode;
        public bool IsCarrying => _isCaught && IsVictimAlive;

        // Let go: the player it carried was thrown, dropped or given up.
        public event Action<TentacleGrabberHand> LetGone;

        // Comes out of the void at rootWorld and reaches for the victim; throwTo is where Throw lands them. Its
        // goneSeconds is how long it takes to sink away once it lets go.
        public void Catch(int id, ulong targetId, ITentacleCatchable victim, Vector3 rootWorld, Quaternion rootRotation, float grabSeconds, float goneSeconds,
                          Vector3 throwTo) {
            _victim = victim;
            _isCaught = false;
            _goneSeconds = goneSeconds;
            _throwTo = throwTo;
            _phase = Phase.Reaching;
            _age = 0f;
            _phaseAge = 0f;
            _body.PinsTipOnGrip = false;
            // Measured in the bind pose, before it comes out: out, the segments are pulled apart a little.
            _holdRadius = Mathf.Max(1f, _body.ReachMeters * _holdReachShare);
            _body.Show(id, targetId, null, victim.GripPoint, rootWorld, rootRotation, grabSeconds);
        }

        // Knocked off (a slap, guns, an explosion) or the run ends: the player drops as they are, and it sinks away.
        public void LetGo() {
            if (_phase == Phase.Done)
                return;

            if (IsCarrying)
                _victim.Free();

            _isCaught = false;
            Finish();
        }

        private void FixedUpdate() {
            if (_phase == Phase.Done || _body == null)
                return;

            if (!_body.IsHolding) {
                LetGo();
                return;
            }

            if (_victim != null && !IsVictimAlive) {
                _victim = null;
                _isCaught = false;
                if (_phase != Phase.FollowingThrough) {
                    Finish();
                    return;
                }
            }

            float dt = Time.fixedDeltaTime;
            _age += dt;
            _phaseAge += dt;
            switch (_phase) {
                case Phase.Reaching:
                    Reach();
                    break;
                case Phase.Lifting:
                    _body.SetGrip(null, Vector3.Lerp(_from, _liftPoint, Mathf.SmoothStep(0f, 1f, _phaseAge / _liftSeconds)));
                    if (_phaseAge >= _liftSeconds)
                        Enter(Phase.Holding);
                    break;
                case Phase.Holding:
                    _body.SetGrip(null, _liftPoint);
                    if (_mode == TentacleGrabberMode.Throw && _phaseAge >= _holdBeforeThrowSeconds)
                        StartWindUp();
                    break;
                case Phase.WindingUp:
                    WindUp();
                    break;
                case Phase.Swinging:
                    Swing();
                    break;
                case Phase.FollowingThrough:
                    _body.SetGrip(null, ArcPoint(_swingEndDegrees));
                    if (IsCarrying && (VictimAngle() >= _releaseDegrees || _phaseAge >= _followThroughSeconds))
                        Throw();

                    if (_phaseAge >= _followThroughSeconds) {
                        Finish();
                        return;
                    }

                    break;
            }

            if (IsCarrying)
                _victim.HoldAt(_body.TipPosition, _body.TipVelocity);
        }

        private void Reach() {
            Vector3 grip = _victim.GripPoint;
            _body.SetGrip(null, grip);
            if (_body.IsOut && Vector3.Distance(_body.TipPosition, grip) <= _catchMeters) {
                if (!_victim.CanBeCaught) {
                    _victim = null;
                    Finish();
                    return;
                }

                _victim.Catch();
                _isCaught = true;
                _body.IgnoreParts(_victim.Parts, true);
                Vector3 root = _body.RootPosition;
                Vector3 outward = Vector3.ProjectOnPlane(grip - root, Vector3.up);
                outward = outward.sqrMagnitude > 0.0001f ? outward.normalized : Vector3.zero;
                _from = _body.TipPosition;
                float radians = _liftOutDegrees * Mathf.Deg2Rad;
                _liftPoint = root + (Vector3.up * Mathf.Cos(radians) + outward * Mathf.Sin(radians)) * _holdRadius;
                Enter(Phase.Lifting);
                return;
            }

            if (_age >= _giveUpSeconds) {
                _victim = null;
                Finish();
            }
        }

        // The arc: around the root, in the upright plane through the throw point, as far out as the lift point. Its
        // angle is from straight up, positive toward the throw. The lift point's sideways offset from that plane fades
        // out over the wind-up.
        private void StartWindUp() {
            Vector3 root = _body.RootPosition;
            Vector3 toThrow = Vector3.ProjectOnPlane(_throwTo - root, Vector3.up);
            _arcForward = toThrow.sqrMagnitude > 0.0001f ? toThrow.normalized : transform.forward;
            Vector3 lift = _liftPoint - root;
            _arcSide = lift - Vector3.Project(lift, _arcForward) - Vector3.Project(lift, Vector3.up);
            Vector3 inPlane = lift - _arcSide;
            _arcRadius = _holdRadius;
            _liftAngle = Mathf.Atan2(Vector3.Dot(inPlane, _arcForward), Vector3.Dot(inPlane, Vector3.up)) * Mathf.Rad2Deg;
            _body.GripPullScale = _swingPullScale;
            Enter(Phase.WindingUp);
        }

        private void WindUp() {
            float t = Mathf.SmoothStep(0f, 1f, _phaseAge / _windUpSeconds);
            _body.SetGrip(null, ArcPoint(Mathf.Lerp(_liftAngle, -_windUpDegrees, t)) + _arcSide * (1f - t));
            if (_phaseAge >= _windUpSeconds)
                Enter(Phase.Swinging);
        }

        // Speeds up all the way (ease-in): slow out of the wind-up, a whip at the end.
        private void Swing() {
            float t = Mathf.Clamp01(_phaseAge / _swingSeconds);
            float angle = Mathf.Lerp(-_windUpDegrees, _swingEndDegrees, t * t);
            _body.SetGrip(null, ArcPoint(angle));
            if (IsCarrying && VictimAngle() >= _releaseDegrees)
                Throw();

            if (t >= 1f) {
                _body.GripPullScale = 1f;
                Enter(Phase.FollowingThrough);
            }
        }

        // Where the player really is on the arc (they trail the tip on a fast swing): they are let go once they, not
        // the tip, pass the release angle, so they leave over the deck, where gravity brings the lob down.
        private float VictimAngle() {
            Vector3 fromRoot = _victim.GripPoint - _body.RootPosition;
            return Mathf.Atan2(Vector3.Dot(fromRoot, _arcForward), Vector3.Dot(fromRoot, Vector3.up)) * Mathf.Rad2Deg;
        }

        private Vector3 ArcPoint(float degrees) {
            float radians = degrees * Mathf.Deg2Rad;
            return _body.RootPosition + (Vector3.up * Mathf.Cos(radians) + _arcForward * Mathf.Sin(radians)) * _arcRadius;
        }

        // Let go with the velocity of a lob that tops out _throwApexMeters above the higher end and comes down on the
        // throw point.
        private void Throw() {
            _victim.Throw(TentacleThrowRule.LobVelocity(_victim.GripPoint, _throwTo, _throwApexMeters, -Physics.gravity.y));
            _isCaught = false;
        }

        private void Finish() {
            if (_victim != null)
                _body.IgnoreParts(_victim.Parts, false);

            _phase = Phase.Done;
            _body.GripPullScale = 1f;
            _body.Release(_goneSeconds);
            LetGone?.Invoke(this);
        }

        private void Enter(Phase phase) {
            _phase = phase;
            _phaseAge = 0f;
        }

        private bool IsVictimAlive =>
            _victim != null && (_victim as UnityEngine.Object) != null;
    }
}
