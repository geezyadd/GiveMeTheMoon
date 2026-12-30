using Features.CameraModule.Contracts;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.PlayerStats;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // A player standing on the hooked rock walks over it like over a small planet: on the owner's peer the walk keys move
    // the planted point along the surface (RockWalkSurface) with the walk's own speeds and accelerations, the plant's hold
    // brings the body along, and the rope is hooked anew at the feet once it trails too far behind. The server gets the
    // place a few times a second. Every peer shows the walk's animation from how the planted point moves.
    public sealed class GrappleRockWalk : MonoBehaviour {
        // How fast the planted point's speed, seen on a copy through the synced steps, settles, seconds.
        private const float SHOWN_SPEED_SECONDS = 0.15f;

        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private PlayerStatEntity _stats;

        private readonly RockWalkSurface _surface = new();
        private readonly RockWalkFrame _keys = new();

        private GrappleConfiguration _configuration;
        private CharacterInputBuffer _input;
        private ILocalViewDirectionSource _view;
        private RockGround _rock;
        private Vector3 _velocity;
        private Vector3 _lastLocalPoint;
        private Vector3 _shownVelocity;
        private float _sendAt;
        private bool _hasUnsentStep;

        // The local player has made a step on the rock it stands on now.
        public bool HasWalked { get; private set; }

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration, CharacterInputBuffer input,
            ILocalViewDirectionSource view) {
            _configuration = configuration;
            _input = input;
            _view = view;
        }

        private void OnDisable() =>
            SetRock(RockGround.None);

        private void FixedUpdate() {
            if (_configuration == null || _grapple.isOwned == false)
                return;

            if (TryGetGround(out Vector3 point, out Vector3 normal) == false)
                return;

            Walk(point, normal, Time.fixedDeltaTime);
            Send();
        }

        private void Update() {
            if (TryGetGround(out Vector3 point, out _) == false) {
                _movable.SurfaceStance.SetWalk(Vector3.zero);
                return;
            }

            Vector3 velocity = _grapple.isOwned ? _velocity : MeasureVelocity(point, Time.deltaTime);
            float walkSpeed = Mathf.Max(_stats.Read(PlayerStatType.WalkSpeed), 0.01f);
            Vector3 wish = Quaternion.Inverse(_movable.SurfaceStance.Tilt) * velocity / walkSpeed;
            _movable.SurfaceStance.SetWalk(Vector3.ClampMagnitude(wish, 1f));
        }

        // The place stood on now, once the body has landed there; a new rock is taken in, none is let go.
        private bool TryGetGround(out Vector3 point, out Vector3 normal) {
            RockGround rock = RockGround.None;
            bool isStanding = _grapple.TryGetPlant(out point, out normal) && _movable.SurfaceStance.IsStanding
                              && _grapple.TryGetRock(out rock);
            SetRock(isStanding ? rock : RockGround.None);
            return _rock.IsThere;
        }

        private void SetRock(RockGround rock) {
            if (_rock.Equals(rock))
                return;

            _rock = rock;
            _surface.Set(rock);
            _velocity = Vector3.zero;
            _shownVelocity = Vector3.zero;
            _hasUnsentStep = false;
            HasWalked = false;
            if (rock.IsThere && _grapple.TryGetPlant(out Vector3 point, out _))
                _lastLocalPoint = rock.ToLocalPoint(point);
        }

        private void Walk(Vector3 point, Vector3 normal, float deltaTime) {
            Vector2 stick = _input.IsBlocked ? Vector2.zero : _input.MoveStick;
            float screenShare = 1f - Mathf.Exp(-deltaTime / _configuration.WalkScreenFollowSeconds);
            Vector3 wish = _keys.Read(stick, _view.Forward, _view.Right, normal, screenShare);
            bool isSteering = wish != Vector3.zero;
            float speed = _stats.Read(_input.SprintHeld ? PlayerStatType.SprintSpeed : PlayerStatType.WalkSpeed);
            float rate = _stats.Read(isSteering ? PlayerStatType.Acceleration : PlayerStatType.Deceleration);
            _velocity = Vector3.MoveTowards(_velocity, wish * speed, rate * deltaTime);
            if (_velocity.sqrMagnitude < 0.0001f || _surface.IsWalkable == false) {
                _velocity = Vector3.zero;
                return;
            }

            Vector3 from = point;
            Vector3 walkedNormal = normal;
            if (_surface.TryStep(ref point, ref walkedNormal, _velocity * deltaTime, _configuration.PlantStandHeight) == false) {
                _velocity = Vector3.zero;
                return;
            }

            // The speed and the keys turn with the surface, so they stay along it round an edge.
            Quaternion surfaceTurn = Quaternion.FromToRotation(normal, walkedNormal);
            _velocity = surfaceTurn * _velocity;
            // An edge of a flying top has held the step back: no speed is kept against it.
            if (_rock.Top != null)
                _velocity = Vector3.ProjectOnPlane(point - from, normal) / deltaTime;
            _keys.Turn(surfaceTurn);
            _grapple.WalkPlant(_rock.ToLocalPoint(point), _rock.ToLocalDirection(walkedNormal), HookPoint(point));
            _hasUnsentStep = true;
            HasWalked = true;
        }

        // Where the rope is hooked, in the rock's space: where it was, or at the feet once that is too far behind.
        private Vector3 HookPoint(Vector3 feet) {
            Vector3 hook = _grapple.Anchor.Point;
            return Vector3.Distance(_rock.ToWorldPoint(hook), feet) > _configuration.WalkRopeStep
                ? _rock.ToLocalPoint(feet)
                : hook;
        }

        private void Send() {
            if (_hasUnsentStep == false || Time.time < _sendAt)
                return;

            _sendAt = Time.time + _configuration.WalkSendSeconds;
            _hasUnsentStep = false;
            _grapple.SendWalkedPlant();
        }

        private Vector3 MeasureVelocity(Vector3 point, float deltaTime) {
            if (deltaTime <= 0f)
                return _shownVelocity;

            Vector3 local = _rock.ToLocalPoint(point);
            Vector3 measured = _rock.ToWorldVector(local - _lastLocalPoint) / deltaTime;
            _lastLocalPoint = local;
            _shownVelocity = Vector3.Lerp(_shownVelocity, measured, 1f - Mathf.Exp(-deltaTime / SHOWN_SPEED_SECONDS));
            return _shownVelocity;
        }
    }
}
