using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Body;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // A player's rope. The owner asks the server to hook it at a point it aimed at or to let go; the server syncs the
    // anchor, so every peer (a late joiner too) knows where each rope is hooked. A rope hooked close keeps the distance
    // at the hook as its length, so it only pulls once something moves away; a far one reels in (GrappleRope.LengthAfter).
    public sealed class PlayerGrapple : NetworkBehaviour {
        [SerializeField] private CharacterMovableBase _movable;

        [SyncVar] private GrappleAnchor _anchor;

        private GrappleConfiguration _configuration;
        private GrappleRope _rope;

        public GrappleAnchor Anchor => _anchor;
        public IMovableBody Body => _movable.DrivenBody;
        public Vector3 Origin => _movable.DrivenBody.Position + Vector3.up * _configuration.OriginHeight;

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration, GrappleRope rope) {
            _configuration = configuration;
            _rope = rope;
        }

        public override void OnStopServer() =>
            _anchor = GrappleAnchor.None;

        // The point is in the target's local space, or in world space with no target.
        public void RequestHook(NetworkIdentity target, Vector3 point) =>
            CmdHook(target, point);

        public void RequestRelease() =>
            CmdRelease();

        // Where the rope's far end is on this peer and what it is on (null for a fixed point or a missing target).
        public bool TryGetAnchorPoint(out Vector3 point, out NetworkIdentity target) {
            point = default;
            target = null;
            if (_anchor.IsHooked == false)
                return false;

            if (_anchor.TargetNetId == GrappleAnchor.NO_TARGET) {
                point = _anchor.Point;
                return true;
            }

            if (TryFindSpawned(_anchor.TargetNetId, out target) == false)
                return false;

            point = target.transform.TransformPoint(_anchor.Point);
            return true;
        }

        [Server]
        public void ServerRelease() =>
            _anchor = GrappleAnchor.None;

        [Command]
        private void CmdHook(NetworkIdentity target, Vector3 point) {
            Vector3 worldPoint = target != null ? target.transform.TransformPoint(point) : point;
            // The rope hooks at any distance (since 2026-12-16): its length is that distance, the pull is the same.
            float distance = Vector3.Distance(Origin, worldPoint);
            if (target == netIdentity)
                return;

            uint targetNetId = target != null ? target.netId : GrappleAnchor.NO_TARGET;
            _anchor = new GrappleAnchor(targetNetId, point, _rope.LengthAt(distance), NetworkTime.time);
        }

        [Command]
        private void CmdRelease() =>
            _anchor = GrappleAnchor.None;

        private static bool TryFindSpawned(uint netId, out NetworkIdentity identity) {
            bool isFound = NetworkServer.active
                ? NetworkServer.spawned.TryGetValue(netId, out identity)
                : NetworkClient.spawned.TryGetValue(netId, out identity);
            return isFound && identity != null;
        }
    }
}
