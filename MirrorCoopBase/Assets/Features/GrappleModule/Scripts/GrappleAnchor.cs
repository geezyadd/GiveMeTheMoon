using System;
using UnityEngine;

namespace Features.GrappleModule {
    // Where a player's rope is hooked, synced as a whole. With no target the point is in world space, otherwise in
    // the target's local space, so the hook rides with what it is on.
    [Serializable]
    public struct GrappleAnchor : IEquatable<GrappleAnchor> {
        public const uint NO_TARGET = 0;

        public bool IsHooked;
        public uint TargetNetId;
        public Vector3 Point;
        public float Length;

        public static GrappleAnchor None => default;

        public GrappleAnchor(uint targetNetId, Vector3 point, float length) {
            IsHooked = true;
            TargetNetId = targetNetId;
            Point = point;
            Length = length;
        }

        public bool Equals(GrappleAnchor other) =>
            IsHooked == other.IsHooked && TargetNetId == other.TargetNetId && Point == other.Point &&
            Mathf.Approximately(Length, other.Length);

        public override bool Equals(object obj) =>
            obj is GrappleAnchor other && Equals(other);

        public override int GetHashCode() =>
            HashCode.Combine(IsHooked, TargetNetId, Point, Length);
    }
}
