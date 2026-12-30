using Features.CameraModule.Contracts;
using Features.CharacterMovableModule.Scripts.Body;
using UnityEngine;
using Zenject;

namespace Features.CharacterMovableModule.Scripts.Drift {
    // A player's body drifting in open space, on every peer that simulates it. The body the movement drives (the
    // ragdoll, or the capsule) is weightless and the movement neither walks nor jumps. On the peer that simulates the
    // body for real (its owner; the server for an AI body) each physics step the velocity fades to a slow drift
    // (CharacterDriftMotion) and the move keys push it a little along the view, when the settings let them (an AI body: its controls'
    // IDriftSteering), the push turning toward the keys over a moment (CharacterDriftPushDirection), but not while the body lies limp in a knockdown: then it only drifts. A copy of someone else's
    // body keeps its velocity: the packets bring the owner's, push and fade together. A copy that faded on its own
    // between packets lost speed every step (at 26 m/s about 0.6 m/s a step) and got it back with each packet: a
    // steady shake.
    // Who starts and ends a drift is the ship's overboard rule.
    public sealed class CharacterDrift : MonoBehaviour {
        [SerializeField] private CharacterMovableBase _movable;

        private readonly CharacterDriftMotion _motion = new CharacterDriftMotion();
        private readonly CharacterDriftPushDirection _pushDirection = new CharacterDriftPushDirection();
        private readonly CharacterDriftKeysTurn _keysTurn = new CharacterDriftKeysTurn();

        private CharacterInputBuffer _characterInputBuffer;
        private ILocalViewDirectionSource _localViewDirectionSource;
        private CharacterDriftSettings _settings;
        private DriftPushScaleModel _driftPushScaleModel;

        public bool IsDrifting => _movable.IsDrifting;
        // The body that drifts now: the one the movement drives.
        public IMovableBody Body => _movable.DrivenBody;
        // The movement that drives that body.
        public CharacterMovableBase Movable => _movable;
        public bool IsOwnBody => _movable.isOwned;
        // The numbers of the last drift (null before the first one).
        public CharacterDriftSettings Settings => _settings;
        // The flight the body turns by, on top of its real one: the move keys turn it more than they push it.
        public Vector3 KeysTurnFlight => _keysTurn.Flight;

        [Inject]
        private void InjectDependencies(
            CharacterInputBuffer characterInputBuffer,
            ILocalViewDirectionSource localViewDirectionSource,
            DriftPushScaleModel driftPushScaleModel) {
            _characterInputBuffer = characterInputBuffer;
            _localViewDirectionSource = localViewDirectionSource;
            _driftPushScaleModel = driftPushScaleModel;
        }

        private void OnDisable() =>
            End();

        private void FixedUpdate() {
            // Nobody simulates the body on this peer (a copy before its first packet) or something holds it.
            if (IsDrifting == false || _movable.ActiveControls == null)
                return;

            _keysTurn.Step(ReadTurnDirection(), _settings, Time.fixedDeltaTime);
            // A copy: weightless, at the packets' velocity (see above).
            if (_movable.SimulatesSelf == false)
                return;

            IMovableBody body = _movable.DrivenBody;
            if (body.IsKinematic)
                return;

            // On a rock's surface the move keys walk it (SurfaceStance), they do not push.
            Vector3 wanted = _movable.IsKnockedDown || _movable.SurfaceStance.IsStanding ? Vector3.zero : ReadPush();
            Vector3 push = _pushDirection.Step(wanted, _settings.PushTurnPerSecond, Time.fixedDeltaTime);
            body.SetVelocity(_motion.Step(body.Velocity, push, _settings, Time.fixedDeltaTime, _driftPushScaleModel.Scale * OwnPushScale()));
        }

        // The body keeps the velocity it has at this moment (the exit velocity in the world).
        public void Begin(CharacterDriftSettings settings) {
            if (IsDrifting)
                return;

            _settings = settings;
            _pushDirection.Reset();
            _keysTurn.Reset();
            _movable.SetDrifting(true);
        }

        public void End() {
            if (IsDrifting)
                _movable.SetDrifting(false);
        }

        // The owner's move keys, or the AI's steering of a body the server simulates; a copy is not pushed here.
        private Vector3 ReadPush() {
            if (_movable.isOwned)
                return ReadPushDirection();

            return _movable.SimulatesSelf && _movable.ActiveControls is IDriftSteering steering
                ? steering.ReadDriftPush()
                : Vector3.zero;
        }

        // An AI body's own push scale (a pirate flies faster than a player pushes); 1 for everyone else.
        private float OwnPushScale() =>
            _movable.isOwned == false && _movable.SimulatesSelf && _movable.ActiveControls is IDriftSteering steering
                ? steering.DriftPushScale
                : 1f;

        // Where the move keys turn the body: the owner's along the view, a copy's from the packets, which have the keys
        // only flat. Not on a rope's flight to a rock, which has its own poses; an AI body turns by its real flight.
        private Vector3 ReadTurnDirection() {
            if (_settings.MoveKeysPush == false || _movable.IsLaunched || _movable.IsKnockedDown
                || _movable.SurfaceStance.IsActive)
                return Vector3.zero;

            if (_movable.isOwned)
                return ReadPushDirection();

            return _movable.SimulatesSelf ? Vector3.zero : _movable.ActiveControls.ReadWish();
        }

        private Vector3 ReadPushDirection() {
            bool doKeysPush = _settings.MoveKeysPush || _driftPushScaleModel.IsForcedOn;
            if (doKeysPush == false || _characterInputBuffer.IsBlocked)
                return Vector3.zero;

            Vector2 stick = _characterInputBuffer.MoveStick;
            return _localViewDirectionSource.Forward * stick.y + _localViewDirectionSource.Right * stick.x;
        }
    }
}
