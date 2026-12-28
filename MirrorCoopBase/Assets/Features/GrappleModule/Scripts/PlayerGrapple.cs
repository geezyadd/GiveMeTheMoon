using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Body;
using Features.CharacterMovableModule.Scripts.Landing;
using Features.DiveModule;
using Features.FloatingControllerModule;
using Features.PlayerLifeModule.Scripts;
using Features.PlayerReplicaModule;
using Features.RunLogModule.Contracts;
using Features.UpgradeModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // A player's rope. The owner asks the server to hook it at a point it aimed at or to let go; the server syncs the
    // anchor, so every peer (a late joiner too) knows where each rope is hooked. A rope hooked close keeps the distance
    // at the hook as its length, so it only pulls once something moves away; a far one reels in (GrappleRope.LengthAfter).
    public sealed class PlayerGrapple : NetworkBehaviour {

        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private PlayerUpgrades _upgrades;

        [SyncVar] private GrappleAnchor _anchor;
        // The first flight of a run goes by rocks far apart: the rope has no reach limit on it. Only the server knows who flies it.
        [SyncVar] private bool _isOnFirstFlight;

        private GrappleConfiguration _configuration;
        private GrappleRope _rope;
        private DiveFirstFlightModel _firstFlight;
        private IRunLog _runLog;

        // The owner's rope and feet after its own steps over the rock, ahead of the synced anchor; used while it is the
        // same planted hook.
        private GrappleAnchor _walkedAnchor;
        private double _letGoPullTime = double.NaN;
        private BodyStateChannel _channel;
        private readonly StillRockFinder _stillRocks = new();

        public GrappleAnchor Anchor =>
            isOwned && _anchor.IsPlanted && _walkedAnchor.IsSameHook(_anchor) ? _walkedAnchor : _anchor;
        public IMovableBody Body => _movable.DrivenBody;

        // What this player rides that the others' ropes hold instead of the player; null while they ride nothing.
        public RopeHandle Handle { get; set; }

        // The rope pulls now: a player who hooked it from a floor hops to the top first.
        public bool IsPulling => IsLetGo == false && NetworkTime.time >= Anchor.PullTime;

        // Hooked, and the player still hops off what they stood on: the rope does not pull yet.
        public bool IsWaitingToPull => Anchor.IsHooked && IsLetGo == false && NetworkTime.time < Anchor.PullTime;

        // The owner has let go of this hook (LetGo) and the server has not answered yet.
        public bool IsLetGo => Anchor.IsHooked && Anchor.PullTime.Equals(_letGoPullTime);

        // What the flight to the planted rock shows.
        public RockFlightPlan FlightPlan { get; } = new();

        // The landing on the rock the rope takes the player to (RockSomersault sets it).
        public FloorLanding Landing => _movable.SurfaceStance.Landing;

        // The rope takes the player over to a near rock (RockHopFlight).
        public bool IsHopping => FlightPlan.IsHopOf(Anchor.PullTime);

        // How long the rope still pulls the player to its rock; 0 with no rock, or before it pulls.
        public float FlightSecondsLeft {
            get {
                if (IsPulling == false || TryGetAnchorPoint(out Vector3 point, out _) == false
                    || TryGetRock(out RockGround rock) == false)
                    return 0f;

                if (TryGetPlant(out Vector3 plant, out Vector3 normal)) {
                    Vector3 spot = plant + normal * _configuration.PlantStandHeight;
                    Vector3 toSpot = (rock.Top != null ? rock.Top.AimAt(Body.Position, spot) : spot) - Body.Position;
                    float closing = Vector3.Dot(VelocityTo(rock), toSpot.normalized);
                    return IsHopping
                        ? RockHopFlight.SecondsLeft(toSpot.magnitude, closing, _configuration.RockHopSeconds)
                        : GrappleRope.FlungSeconds(toSpot.magnitude, closing, _configuration.PlantMaxAcceleration);
                }

                Vector3 toAnchor = point - Origin;
                float closingSpeed = Vector3.Dot(Body.Velocity, toAnchor.normalized);
                return GrappleRope.FlightSeconds(toAnchor.magnitude, closingSpeed, _rope.ReelSpeedOf(Reach));
            }
        }

        // The body's speed that brings it to the rock. A flying top is fast, so there it is the speed against it; in a physics
        // step a body that rides it already has only that speed (RagdollCarrierRide).
        private Vector3 VelocityTo(RockGround rock) {
            bool isAgainstIt = rock.Top == null
                               || (Time.inFixedTimeStep && ReferenceEquals(Body.Rider?.Carrier, rock.Top.Carrier));
            return isAgainstIt ? Body.Velocity : Body.Velocity - rock.VelocityAt(Body.Position);
        }

        // The owner's peer: the body rides this carrier, whatever is under its feet (null: none).
        public void Ride(ICarrier carrier) =>
            _movable.SurfaceStance.Carrier = carrier;

        // The rope pulls the body this step (the owner's peer).
        public void ReportPull() =>
            _movable.ReportPull();

        public Vector3 Origin => _movable.DrivenBody.Position + Vector3.up * _configuration.OriginHeight;

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration, GrappleRope rope,
            DiveFirstFlightModel firstFlight, IRunLog runLog) {
            _runLog = runLog;
            _firstFlight = firstFlight;
            _configuration = configuration;
            _rope = rope;
        }

        public override void OnStartServer() {
            _channel = GetComponent<BodyStateChannel>();
            _channel.OnPlaced += OnPlacedByServer;
        }

        public override void OnStopServer() {
            if (_channel != null)
                _channel.OnPlaced -= OnPlacedByServer;

            _anchor = GrappleAnchor.None;
        }

        // Put somewhere else (a run's start, a respawn): the rope would drag the player back to where it is hooked.
        private void OnPlacedByServer(byte placeCount) =>
            ServerRelease("moved");

        private void Update() {
            if (isServer)
                _isOnFirstFlight = _firstFlight.IsOn(netId);
        }

        // How far the rope can hook, metres: the player's upgrade. No limit on the first flight and with no run on (the lobby).
        public float Reach =>
            _isOnFirstFlight || _upgrades.IsRunOn == false
                ? float.PositiveInfinity
                : _upgrades.ValueOf(_configuration.ReachUpgrade);

        // The rope's length now: a far hook reels in, on a RopeHandle to its own length.
        public float RopeLength {
            get {
                double seconds = NetworkTime.time - Anchor.PullTime;
                return TryFindSpawned(Anchor.TargetNetId, out NetworkIdentity target) && TryGetHandle(target, out RopeHandle handle)
                    ? _rope.LengthAfter(Anchor.Length, seconds, handle.ReelSpeed, handle.TowLength)
                    : _rope.LengthAfter(Anchor.Length, seconds, _rope.ReelSpeedOf(Reach));
            }
        }

        public bool IsInReach(Vector3 worldPoint) =>
            Vector3.Distance(Origin, worldPoint) <= Reach;

        // The point is in the target's local space, or in world space with no target.
        // The target goes as its net id, not as a NetworkIdentity: one the server has already destroyed (a rock that
        // burst while the request was on its way) would arrive as null and turn the target-local point into a world
        // point near the origin, hooking the station.
        // A player who hops off a floor or a rock first (GrappleLaunch) is pulled only from about the top of the hop.
        public void RequestHook(NetworkIdentity target, Vector3 point, GrappleHopKind hop) =>
            CmdHook(target != null ? target.netId : GrappleAnchor.NO_TARGET, point, hop);

        public void RequestRelease() =>
            CmdRelease();

        // The owner's peer: the rope stops pulling at once, without waiting for the server.
        public void LetGo() {
            if (Anchor.IsHooked == false || IsLetGo)
                return;

            _letGoPullTime = Anchor.PullTime;
            RequestRelease();
        }

        // Landed on the rock the rope planted the feet on: the rope is no longer needed to stay there.
        public bool IsStandingOnRock =>
            Anchor.IsPlanted && IsPulling && _movable.SurfaceStance.IsStanding;

        // Standing on the planted rock, or about to land on it: letting go of the button keeps the rope then.
        public bool IsLandingOnRock {
            get {
                if (IsStandingOnRock)
                    return true;
                return TryGetSpotDistance(out float distance)
                    && (IsHopping || distance <= _configuration.LandingKeepDistance
                        || distance <= Body.Velocity.magnitude * _configuration.LandingKeepSeconds);
            }
        }

        // The planted rope holds the body at the rock: it stands there, or is as near its standing spot as the rope is
        // kept from (it hangs a little off it, or still swings).
        public bool IsHeldAtRock =>
            IsStandingOnRock || (TryGetSpotDistance(out float distance) && distance <= _configuration.LandingKeepDistance);

        // How far the body is from where it stands on the planted rock; none with no plant.
        public bool TryGetSpotDistance(out float distance) {
            distance = 0f;
            if (TryGetPlant(out Vector3 point, out Vector3 normal) == false)
                return false;

            distance = Vector3.Distance(Body.Position, point + normal * _configuration.PlantStandHeight);
            return true;
        }

        // The owner's peer: lets go of the rock that holds it and pushes the body off it along the surface's normal.
        public bool TryJumpOff() {
            if (IsHeldAtRock == false || TryGetPlant(out _, out Vector3 normal) == false)
                return false;

            Vector3 rockVelocity = TryGetRock(out RockGround rock) ? rock.VelocityAt(Body.Position) : Vector3.zero;
            LetGo();
            // The feet could stand on a flying top without the rope: it would hold the body back.
            if (rock.Top != null)
                Body.PauseSupport();
            Body.AddVelocityChange(RockPushOff.VelocityChange(Body.Velocity - rockVelocity, normal, _configuration.JumpOffSpeed));
            return true;
        }

        // Plants the player's feet on the hooked rock, at any distance: the plant's hold flings the body there. Point and
        // normal in its local space (in world space on a still rock).
        public void RequestPlant(Vector3 point, Vector3 normal) =>
            CmdPlant(point, normal);

        // The owner walked on the rock: the feet and the hook move at once on its peer (all in the target's local space);
        // SendWalkedPlant passes the place on.
        public void WalkPlant(Vector3 point, Vector3 normal, Vector3 hookPoint) =>
            _walkedAnchor = Anchor.WithWalk(point, normal.normalized, hookPoint);

        public void SendWalkedPlant() {
            if (_walkedAnchor.IsSameHook(_anchor))
                CmdWalk(_walkedAnchor.TargetNetId, _walkedAnchor.PlantPoint, _walkedAnchor.PlantNormal, _walkedAnchor.Point);
        }

        // Where the feet are planted on this peer: the point and the surface's normal in world space; none before the rope
        // pulls.
        public bool TryGetPlant(out Vector3 point, out Vector3 normal) {
            point = default;
            normal = Vector3.up;
            if (Anchor.IsPlanted == false || IsPulling == false || TryGetAnchorPoint(out _, out NetworkIdentity target) == false)
                return false;

            // A still rock has no target: the place on it is in world space.
            Transform frame = RockGround.FrameOf(target);
            point = frame != null ? frame.TransformPoint(Anchor.PlantPoint) : Anchor.PlantPoint;
            normal = (frame != null ? frame.TransformDirection(Anchor.PlantNormal) : Anchor.PlantNormal).normalized;
            return true;
        }

        // What the rope is on, if that is something the feet can be planted on: whatever is spawned, or a huge still rock.
        // Not what only tows the player (a RopeHandle with no top): there is no flight to its end.
        public bool TryGetRock(out RockGround rock) {
            rock = RockGround.None;
            if (TryGetAnchorPoint(out _, out NetworkIdentity target) == false 
                || (TryGetHandle(target, out RopeHandle handle) && handle.Top == null))
                return false;

            if (target != null)
                rock = new RockGround(target);
            else if (_stillRocks.TryFind(Anchor, out MeshCollider still))
                rock = new RockGround(still);

            return rock.IsThere;
        }

        // Where the rope's far end is on this peer and what it is on (null for a fixed point or a missing target).
        public bool TryGetAnchorPoint(out Vector3 point, out NetworkIdentity target) {
            point = default;
            target = null;
            if (Anchor.IsHooked == false)
                return false;

            if (Anchor.TargetNetId == GrappleAnchor.NO_TARGET) {
                point = Anchor.Point;
                return true;
            }

            if (TryFindSpawned(Anchor.TargetNetId, out target) == false)
                return false;

            point = PointOn(target, Anchor.Point);
            return true;
        }

        // On a player the rope holds the visible body's chest: the player object (the capsule) trails behind a flying
        // body and lies apart from a limp one.
        private static Vector3 PointOn(NetworkIdentity target, Vector3 localPoint) {
            if (TryGetHandle(target, out RopeHandle handle))
                return handle.Top != null ? handle.Top.transform.TransformPoint(localPoint) : handle.Point;

            return target.TryGetComponent(out PlayerGrapple player)
                ? player.Origin
                : target.transform.TransformPoint(localPoint);
        }

        // The target is a player riding something the ropes hold, or flies by itself and is held.
        public static bool TryGetHandle(NetworkIdentity target, out RopeHandle handle) {
            handle = null;
            if (target == null)
                return false;

            if (target.TryGetComponent(out PlayerGrapple player))
                handle = player.Handle;
            else if (target.TryGetComponent(out RopeHandle own) && own.Rider == target)
                handle = own;
            return handle != null;
        }

        // It flew by itself and is gone by now: there is nothing to hold.
        private static bool IsHandleGone(NetworkIdentity target) =>
            target != null && target.TryGetComponent(out RopeHandle _) && TryGetHandle(target, out _) == false;

        // The reason goes to the run's log.
        [Server]
        public void ServerRelease(string why) {
            if (_anchor.IsHooked == false)
                return;

            _runLog.Write("rope_released", connectionToClient, $"why={why} seconds={NetworkTime.time - _anchor.PullTime:0.0} planted={_anchor.IsPlanted}");
            _anchor = GrappleAnchor.None;
        }

        [Command]
        private void CmdHook(uint targetNetId, Vector3 point, GrappleHopKind hop) {
            NetworkIdentity target = null;
            if (targetNetId != GrappleAnchor.NO_TARGET && TryFindSpawned(targetNetId, out target) == false)
                return;

            Vector3 worldPoint = target != null ? PointOn(target, point) : point;
            float distance = Vector3.Distance(Origin, worldPoint);
            float slack = _configuration.ReachServerSlack + (TryGetHandle(target, out RopeHandle handle) ? handle.ReachSlack : 0f);
            if (target == netIdentity || distance > Reach + slack || IsDeadPlayer(target) || IsHandleGone(target))
                return;

            double pullTime = NetworkTime.time + _configuration.PullDelaySeconds(hop);
            _anchor = new GrappleAnchor(targetNetId, point, _rope.LengthAt(distance), pullTime);
            _runLog.Count("hooks", connectionToClient);
            _runLog.Write("hooked", connectionToClient, $"to={(target != null ? target.name : "ground")} distance={distance:0} reach={Reach:0} hops={hop}");
        }

        [Command]
        private void CmdRelease() {
            if (_anchor.IsHooked)
                _runLog.Count("releases", connectionToClient);

            ServerRelease("player");
        }

        [Command]
        private void CmdPlant(Vector3 point, Vector3 normal) {
            if (_anchor.IsHooked == false || _anchor.IsPlanted || normal.sqrMagnitude < 0.0001f || IsPlantable(point) == false)
                return;

            _anchor = _anchor.WithPlant(point, normal.normalized);
            _runLog.Count("plants", connectionToClient);
        }

        // The hooked rock is still there; with no target, the point is on a huge still rock and not on a platform.
        private bool IsPlantable(Vector3 point) =>
            _anchor.TargetNetId == GrappleAnchor.NO_TARGET
                ? _stillRocks.TryFindAt(point, out _)
                : TryFindSpawned(_anchor.TargetNetId, out _);

        // Where the owner's feet are on the rock now; the place is the owner's word, like its body.
        [Command]
        private void CmdWalk(uint targetNetId, Vector3 point, Vector3 normal, Vector3 hookPoint) {
            if (_anchor.IsPlanted == false || _anchor.TargetNetId != targetNetId || normal.sqrMagnitude < 0.0001f)
                return;

            _anchor = _anchor.WithWalk(point, normal.normalized, hookPoint);
        }

        // A dead player's body is gone until they are back on the platform.
        private static bool IsDeadPlayer(NetworkIdentity target) =>
            target != null && target.TryGetComponent(out PlayerLifeBody body) && body.Life != null
            && body.LifeState == PlayerLifeState.Dead;

        private static bool TryFindSpawned(uint netId, out NetworkIdentity identity) {
            bool isFound = NetworkServer.active
                ? NetworkServer.spawned.TryGetValue(netId, out identity)
                : NetworkClient.spawned.TryGetValue(netId, out identity);
            return isFound && identity != null;
        }
    }
}
