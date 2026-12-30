using System;
using Features.DiveModule.Planet;
using Features.FloatingControllerModule;
using Mirror;
using UnityEngine;

namespace Features.GrappleModule {
    // What a player's feet can be planted on: a rock of the field, which moves (places on it are kept in its own space),
    // or a huge still rock, one of the planet's remains, which has no network identity (places on it are in world space), or
    // the top of something that flies (RopeTop; places on it are in the top's space).
    public readonly struct RockGround : IEquatable<RockGround> {
        public static RockGround None => default;

        public NetworkIdentity Rock { get; }
        public MeshCollider Still { get; }
        // Null on a rock.
        public RopeTop Top { get; }
        private readonly Transform _frame;
        // A rock that is gone waits in the pool with no net id.
        public bool IsThere => (Rock != null && Rock.netId != 0) || Still != null;

        public RockGround(NetworkIdentity rock) {
            Rock = rock;
            Still = null;
            Top = TopOf(rock);
            _frame = FrameOf(rock);
        }

        public RockGround(MeshCollider still) {
            Rock = null;
            Still = still;
            Top = null;
            _frame = null;
        }

        // The top a rope hooked to it plants the feet on; null on a rock and on what only tows.
        public static RopeTop TopOf(NetworkIdentity target) =>
            target != null && target.TryGetComponent(out RopeHandle handle) ? handle.Top : null;

        // Whose space the places on it are in; the network object of a flying top does not move itself.
        public static Transform FrameOf(NetworkIdentity target) {
            RopeTop top = TopOf(target);
            return top != null ? top.transform : target != null ? target.transform : null;
        }

        public static bool TryGetStill(Collider collider, out MeshCollider still) {
            still = collider as MeshCollider;
            return still != null && still.GetComponentInParent<DivePlanetRemains>() != null;
        }

        public Vector3 ToLocalPoint(Vector3 point) =>
            Rock != null ? _frame.InverseTransformPoint(point) : point;

        public Vector3 ToWorldPoint(Vector3 point) =>
            Rock != null ? _frame.TransformPoint(point) : point;

        public Vector3 ToLocalDirection(Vector3 direction) =>
            Rock != null ? _frame.InverseTransformDirection(direction) : direction;

        public Vector3 ToWorldVector(Vector3 vector) =>
            Rock != null ? _frame.TransformVector(vector) : vector;

        public Vector3 VelocityAt(Vector3 point) =>
            Top != null
                ? CarrierMotion.PointVelocity(Top.Carrier.PoseBefore, Top.Carrier.PoseNow, point, Time.fixedDeltaTime)
                : Rock != null && Rock.TryGetComponent(out Rigidbody body) ? body.GetPointVelocity(point) : Vector3.zero;

        public Collider[] Colliders() {
            if (Rock != null)
                return Rock.GetComponentsInChildren<Collider>();

            return Still != null ? new Collider[] { Still } : Array.Empty<Collider>();
        }

        public bool Equals(RockGround other) =>
            Rock == other.Rock && Still == other.Still;

        public override bool Equals(object obj) =>
            obj is RockGround other && Equals(other);

        public override int GetHashCode() =>
            HashCode.Combine(Rock, Still);
    }
}
