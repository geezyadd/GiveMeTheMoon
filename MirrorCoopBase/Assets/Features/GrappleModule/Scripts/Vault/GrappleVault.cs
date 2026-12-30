using System.Collections.Generic;
using Features.CameraModule.Contracts;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Body;
using Features.CharacterMovableModule.Scripts.Landing;
using Features.ShipModule.Scripts.Overboard;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // On the owner's peer: a player beside or under a platform who hooks it anywhere, or pushes against it with the move
    // keys, is not pressed into its rocks but flies out to the nearest free edge, up round it and over the floor
    // (VaultEdgeFinder, VaultPath), as fast as the turns allow. As soon as a jump from its own speed clears the edge
    // (VaultThrow) the landing's somersault takes the body over the edge and the rope lets go (GrappleFloorLanding); until
    // then no floor counts as a landing (FloorLanding.IsClimbing). The other peers follow the owner's packets.
    public sealed class GrappleVault : MonoBehaviour {
        // How far round the hook its platform is looked for, metres.
        private const float HookRadius = 0.5f;
        // How often a player who is not vaulting is looked at, seconds: they may get under the platform later.
        private const float CheckSeconds = 0.1f;
        // How much farther along the way than the body flies its place may jump in a step.
        private const float ProgressSlack = 1f;
        // Thrown farther off the way than this, the body is not over the crest yet, whatever place of the way is nearest.
        private const float OnWayDistance = 2.5f;
        // The faster it flies, the farther ahead it looks: this many seconds.
        private const float LookAheadSeconds = 0.1f;
        // Not getting on for this long, the vault ends; the next check may find another way.
        private const float StuckSeconds = 0.7f;
        private const float StuckSpeed = 1f;
        // A floor this far under the body: it is over the platform already.
        private const float OverFloorHeight = 8f;

        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private CharacterMovableBase _movable;

        private readonly VaultPath _path = new();
        private readonly List<Vector3> _corners = new();
        private readonly Collider[] _hooked = new Collider[8];

        private GrappleConfiguration _configuration;
        private FloorLandingConfiguration _landingConfiguration;
        private GrappleRope _rope;
        private VaultEdgeFinder _edgeFinder;
        private VaultPush _push;
        private VaultThrow _throw;
        private VaultEdge _edge;
        private float _stuckSeconds;
        private float _checkAt;
        private bool _isOnRope;

        // The vault flies the player over a platform's edge: nothing else moves the body.
        public bool IsVaulting { get; private set; }

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration, FloorLandingConfiguration landingConfiguration,
            GrappleRope rope, CharacterInputBuffer input, ILocalViewDirectionSource view) {
            _configuration = configuration;
            _landingConfiguration = landingConfiguration;
            _rope = rope;
            _edgeFinder = new VaultEdgeFinder(configuration, landingConfiguration);
            _push = new VaultPush(input, view);
            _throw = new VaultThrow(configuration, landingConfiguration);
        }

        private void OnDisable() =>
            End();

        private void FixedUpdate() {
            if (_configuration == null || _grapple.isOwned == false)
                return;

            bool isHooked = TryGetHook(out Vector3 hook);
            if (CanFly() == false || IsVaulting && _isOnRope && isHooked == false) {
                End();
                return;
            }

            if (IsVaulting == false && Time.fixedTime >= _checkAt) {
                _checkAt = Time.fixedTime + CheckSeconds;
                TryBegin(isHooked, hook);
            }

            if (IsVaulting)
                Follow(_movable.DrivenBody);
        }

        private bool TryGetHook(out Vector3 hook) {
            hook = default;
            // What flies and holds the rope is no platform: it tows the player, or the plant takes them onto its top (RopeTop).
            return _grapple.IsPulling && _grapple.TryGetAnchorPoint(out hook, out NetworkIdentity target)
                   && PlayerGrapple.TryGetHandle(target, out _) == false;
        }

        private bool CanFly() =>
            _movable.DrivenBody.IsKinematic == false && _movable.IsHeld == false && _movable.IsKnockedDown == false
            && _movable.SurfaceStance.IsActive == false && _movable.FloorLanding.IsActive == false;

        private void TryBegin(bool isHooked, Vector3 hook) {
            Vector3 position = _movable.DrivenBody.Position;
            if (_movable.IsDrifting == false || TryFindPlatform(isHooked, hook, position, out Bounds floors) == false)
                return;

            if (position.y > floors.max.y + _configuration.VaultMaxStartHeight || IsOverFloor(position)
                || _edgeFinder.TryFindWay(floors, position, _corners, out int crestCorner, out VaultEdge edge) == false
                || position.y > edge.FloorHeight + _configuration.VaultMaxStartHeight)
                return;

            _path.Build(_corners, crestCorner, _configuration.VaultCornerRadius, _configuration.VaultCrestSpeed,
                _configuration.VaultBraking, _configuration.VaultTurnAcceleration);
            _edge = edge;
            _stuckSeconds = 0f;
            _isOnRope = isHooked;
            IsVaulting = true;
            _movable.FloorLanding.IsClimbing = true;
        }

        // The platform the rope is hooked to, or with no rope the one the player pushes against.
        private bool TryFindPlatform(bool isHooked, Vector3 hook, Vector3 position, out Bounds floors) {
            OverboardArea platform = null;
            bool isFound = isHooked
                ? TryFindHookedPlatform(hook, out platform)
                : _grapple.Anchor.IsHooked == false && _push.TryFindPlatform(position, _configuration.VaultPushDistance,
                    _landingConfiguration.FloorMask, out platform);
            floors = default;
            return isFound && platform.TryGetFloorBounds(out floors);
        }

        private bool TryFindHookedPlatform(Vector3 hook, out OverboardArea platform) {
            platform = null;
            int count = Physics.OverlapSphereNonAlloc(hook, HookRadius, _hooked, _landingConfiguration.FloorMask,
                QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count && platform == null; i++)
                platform = _hooked[i].GetComponentInParent<OverboardArea>();

            return platform != null;
        }

        private bool IsOverFloor(Vector3 position) =>
            Physics.Raycast(position, Vector3.down, out RaycastHit hit, OverFloorHeight, _landingConfiguration.FloorMask,
                QueryTriggerInteraction.Ignore)
            && hit.collider.GetComponentInParent<OverboardArea>() != null;

        private void End() {
            if (IsVaulting == false)
                return;

            IsVaulting = false;
            _movable.FloorLanding.IsClimbing = false;
            _movable.SetLaunched(false);
        }

        // Up beside the edge until a jump from there clears it, then the landing's somersault takes the body over.
        private void Follow(IMovableBody body) {
            if (_throw.TryPlan(_edge, body.Position, body.Velocity, out FloorThrow arc)) {
                _movable.FloorLanding.Throw(arc);
                body.PauseSupport();
                return;
            }

            float before = _path.Travelled;
            _path.Advance(body.Position, body.Velocity.magnitude * Time.fixedDeltaTime + ProgressSlack);
            _movable.FloorLanding.IsClimbing =
                _path.IsPastCrest == false || _path.DistanceFrom(body.Position) > OnWayDistance;

            bool isStuck = _path.Travelled - before < StuckSpeed * Time.fixedDeltaTime;
            _stuckSeconds = isStuck ? _stuckSeconds + Time.fixedDeltaTime : 0f;
            if (_stuckSeconds >= StuckSeconds)
                End();
            else
                Fly(body);
        }

        // Weightless also right over the floor, where the open space has let go of the body already.
        private void Fly(IMovableBody body) {
            _movable.SetLaunched(_movable.IsDrifting == false);
            body.PauseSupport();
            _movable.ReportPull();

            float ownSpeed = _isOnRope ? _rope.ReelSpeedOf(_grapple.Reach) : _configuration.VaultPushSpeed;
            float speed = Mathf.Min(ownSpeed, _path.AllowedSpeed());
            float lookAhead = Mathf.Max(_configuration.VaultLookAhead, speed * LookAheadSeconds);
            Vector3 ahead = _path.PointAt(_path.Travelled + lookAhead);
            Vector3 wanted = (ahead - body.Position).normalized * speed;
            body.AddVelocityChange(Vector3.ClampMagnitude(wanted - body.Velocity,
                _configuration.MaxAcceleration * Time.fixedDeltaTime));
        }
    }
}
