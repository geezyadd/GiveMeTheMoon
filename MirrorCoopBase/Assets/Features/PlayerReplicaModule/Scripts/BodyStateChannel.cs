using System;
using Features.AttackModule.Contracts;
using Features.EmoteModule.Contracts;
using Features.PlayerReplicaModule.Configuration;
using Features.PlayerReplicaModule.Packets;
using Features.PlayerReplicaModule.Receiving;
using Features.PlayerReplicaModule.Sending;
using Features.CharacterMovableModule.Scripts;
using Features.FloatingControllerModule;
using Features.GameCoreModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlayerReplicaModule {
    // Carries one player's state packets. The owner sends them unreliably to the server, stamped with when it took each
    // one on the server's clock (a client from Mirror's synced clock; see OwnerStamp for when the server falls back to
    // its own estimate, its time minus half the owner's round trip), and the server forwards them unreliably to everyone else.
    // Every peer that does not own the body keeps the newest packet it got. Packets are always whole, so a lost one
    // only means the next one arrives a little later. A body nobody owns (an AI body) is simulated by the server, which
    // sends its packets the way the host sends its own player's.
    // The server also moves the body here on every peer (IPlayerBodyPlacement): each move has a number the owner puts
    // into its packets from then on, so a copy waits for the first packet sent after the move.
    public sealed class BodyStateChannel : NetworkBehaviour, IPlayerBodyPlacement {
        // A client's own stamp farther than this from the server's estimate is not trusted (its clock is not synced yet).
        private const double MAX_OWNER_STAMP_SKEW_SECONDS = 0.25d;

        [SerializeField] private CharacterMovableBase _movable;

        private readonly BodySendSchedule _schedule = new();
        private readonly PacketSequenceFilter _sequenceFilter = new();
        private readonly BodyStateReceiveStats _receiveStats = new();

        private ReplicaConfiguration _configuration;
        private BodyStateChannelRegistry _registry;
        private BodyStateSampler _sampler;
        private ICarrierRider _carrierRider;
        private ushort _nextSequence;
        private byte _placeCount;

        public bool HasLatest { get; private set; }
        public BodyStatePacket Latest { get; private set; }
        public BodyStateReceiveStats ReceiveStats => _receiveStats;

        // On a peer that does not own the body, for every packet newer than the last one.
        public event Action<BodyStatePacket> OnPacketAccepted;

        // On every peer, when the server moved the body: the number of that move.
        public event Action<byte> OnPlaced;

        // On every peer, when a world shift moved the body: by how much.
        public event Action<Vector3> OnShifted;

        [Inject]
        private void Construct(ReplicaConfiguration configuration, BodyStateChannelRegistry registry) {
            _configuration = configuration;
            _registry = registry;
        }

        private void Awake() {
            _carrierRider = GetComponent<ICarrierRider>();
            _sampler = new BodyStateSampler(_movable, GetComponent<IAttackPresses>(), GetComponent<IEmotePlays>());
        }

        public override void OnStartClient() =>
            _registry?.Add(this);

        public override void OnStartServer() =>
            _registry?.Add(this);

        private void OnDestroy() =>
            _registry?.Remove(this);

        private void FixedUpdate() {
            if (_movable.SimulatesSelf == false || _configuration == null || _movable.Body == null)
                return;

            double now = Time.fixedTimeAsDouble;
            BodyStatePacket packet = _sampler.Sample(_nextSequence);
            packet.PlaceCount = _placeCount;
            if (_schedule.IsDue(packet, now, _configuration.PacketInterval, _configuration.RestingPacketInterval, _configuration.RestingSpeed) == false)
                return;

            _schedule.MarkSent(packet, now);
            _nextSequence = unchecked((ushort)(_nextSequence + 1));
            if (isServer) {
                ServerForward(packet, NetworkTime.localTime);
            } else {
                packet.ServerTime = ReadOwnerServerNow();
                CmdSend(packet);
            }
        }

        // The server's time now as this client sees it: Mirror's predicted time is when a message sent now reaches the
        // server, so half the round trip comes off. Read in a physics step it is that step's time, like the sample.
        private static double ReadOwnerServerNow() =>
            NetworkTime.predictedTime - NetworkTime.rtt * 0.5d;

        [Command(channel = Channels.Unreliable)]
        private void CmdSend(BodyStatePacket packet) {
            double halfRoundTrip = connectionToClient != null ? connectionToClient.rtt * 0.5d : 0d;
            double now = NetworkTime.localTime;
            ServerForward(packet, OwnerStamp.Choose(packet.ServerTime, now - halfRoundTrip, now, MAX_OWNER_STAMP_SKEW_SECONDS));
        }

        [Server]
        private void ServerForward(BodyStatePacket packet, double takenAt) {
            packet.ServerTime = takenAt;
            if (_movable.SimulatesSelf == false)
                Receive(packet, NetworkTime.localTime);

            RpcReceive(packet);
        }

        [ClientRpc(channel = Channels.Unreliable, includeOwner = false)]
        private void RpcReceive(BodyStatePacket packet) {
            // The host's client half shares the server's copy, which got the packet in ServerForward already.
            if (isServer)
                return;

            Receive(packet, NetworkTime.predictedTime);
        }

        private void Receive(BodyStatePacket packet, double serverNow) {
            double now = Time.unscaledTimeAsDouble;
            if (_sequenceFilter.TryAccept(packet.Number) == false) {
                _receiveStats.RecordDropped(now);
                return;
            }

            Latest = packet;
            HasLatest = true;
            _receiveStats.RecordAccepted(serverNow - packet.ServerTime, now);
            OnPacketAccepted?.Invoke(packet);
        }

        [Server]
        public void ServerPlace(Pose pose) {
            _placeCount = unchecked((byte)(_placeCount + 1));
            ApplyPlace(pose.position, pose.rotation, _placeCount);
            RpcPlace(pose.position, pose.rotation, _placeCount);
        }

        [Server]
        public void ServerShift(Vector3 delta) {
            _placeCount = unchecked((byte)(_placeCount + 1));
            ApplyShift(delta, _placeCount);
            RpcShift(delta, _placeCount);
        }

        // Reliable and to the owner too: the owner moves the body it simulates.
        [ClientRpc]
        private void RpcPlace(Vector3 position, Quaternion rotation, byte placeCount) {
            // The host's client half shares the server's body, which ServerPlace moved already.
            if (isServer)
                return;

            ApplyPlace(position, rotation, placeCount);
        }

        [ClientRpc]
        private void RpcShift(Vector3 delta, byte placeCount) {
            if (isServer)
                return;

            ApplyShift(delta, placeCount);
        }

        // The body stands upright whatever the pose says (a spawn point on a rocking ship): its rotation is frozen, and
        // the camera rides on it.
        private void ApplyPlace(Vector3 position, Quaternion rotation, byte placeCount) {
            Rigidbody body = _movable.Body;
            LogPlacement($"place {placeCount} capsule {body.position} -> {position} driven {_movable.DrivenBody.Position}"
                         + $" kinematic {body.isKinematic} held {_movable.IsHeld}");
            MoveBody(body, position, Quaternion.Euler(0f, rotation.eulerAngles.y, 0f));
            body.StopIfDynamic();
            _carrierRider?.DropCarrier();
            // A ragdoll body rides on its own rider; it forgets its carrier too.
            ICarrierRider drivenRider = _movable.DrivenBody.Rider;
            if (drivenRider != _carrierRider)
                drivenRider?.DropCarrier();
            FinishPlace(placeCount);
        }

        private void ApplyShift(Vector3 delta, byte placeCount) {
            Rigidbody body = _movable.Body;
            LogPlacement($"shift {placeCount} by {delta} capsule {body.position} driven {_movable.DrivenBody.Position}");
            MoveBody(body, body.position + delta, body.rotation);
            OnShifted?.Invoke(delta);
            FinishPlace(placeCount);
        }

        // Temporary [BodySplit] diagnostics: every move of the body by the server, on every peer.
        private void LogPlacement(string message) {
            string role = isOwned ? "owner" : "copy";
            Debug.Log($"[BodySplit] {name} net {netId} {role} f{Time.frameCount} t{Time.unscaledTime:F2}: {message}", this);
        }

        // An interpolated body would blend in from where it was until the next physics step, even with the transform
        // set: switching the interpolation off and back drops that old pose.
        private static void MoveBody(Rigidbody body, Vector3 position, Quaternion rotation) {
            RigidbodyInterpolation interpolation = body.interpolation;
            body.interpolation = RigidbodyInterpolation.None;
            body.position = position;
            body.rotation = rotation;
            body.transform.SetPositionAndRotation(position, rotation);
            body.interpolation = interpolation;
        }

        // The owner's packets carry the number from now on; a copy waits for them.
        private void FinishPlace(byte placeCount) {
            _placeCount = placeCount;
            OnPlaced?.Invoke(placeCount);
        }

        // The server's time as this peer sees it now, on the clock the packets' ServerTime is in.
        public static double ReadServerNow() =>
            NetworkServer.active ? NetworkTime.localTime : NetworkTime.predictedTime;
    }
}
