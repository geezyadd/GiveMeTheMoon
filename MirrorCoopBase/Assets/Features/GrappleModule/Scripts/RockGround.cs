using System;
using Features.DiveModule.Planet;
using Mirror;
using UnityEngine;

namespace Features.GrappleModule {
    // What a player's feet can be planted on: a rock of the field, which moves (places on it are kept in its own space),
    // or a huge still rock, one of the planet's remains, which has no network identity (places on it are in world space).
    public readonly struct RockGround : IEquatable<RockGround> {
        public static RockGround None => default;

        public NetworkIdentity Rock { get; }
        public MeshCollider Still { get; }
        public bool IsThere => Rock != null || Still != null;

        public RockGround(NetworkIdentity rock) {
            Rock = rock;
            Still = null;
        }

        public RockGround(MeshCollider still) {
            Rock = null;
            Still = still;
        }

        public static bool TryGetStill(Collider collider, out MeshCollider still) {
            still = collider as MeshCollider;
            return still != null && still.GetComponentInParent<DivePlanetRemains>() != null;
        }

        public Vector3 ToLocalPoint(Vector3 point) =>
            Rock != null ? Rock.transform.InverseTransformPoint(point) : point;

        public Vector3 ToWorldPoint(Vector3 point) =>
            Rock != null ? Rock.transform.TransformPoint(point) : point;

        public Vector3 ToLocalDirection(Vector3 direction) =>
            Rock != null ? Rock.transform.InverseTransformDirection(direction) : direction;

        public Vector3 ToWorldVector(Vector3 vector) =>
            Rock != null ? Rock.transform.TransformVector(vector) : vector;

        public Vector3 VelocityAt(Vector3 point) =>
            Rock != null && Rock.TryGetComponent(out Rigidbody body) ? body.GetPointVelocity(point) : Vector3.zero;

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
