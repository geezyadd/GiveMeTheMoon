using System;
using UnityEngine;

namespace Features.GrappleModule {
    // Where a player's rope is hooked, synced as a whole. With no target the point is in world space, otherwise in
    // the target's local space, so the hook rides with what it is on. A rope on a rock also has the player's
    // feet planted on that rock: the point and the surface's normal, in the target's local space.
    [Serializable]
    public struct GrappleAnchor : IEquatable<GrappleAnchor> {
        public const uint NO_TARGET = 0;

        public bool IsHooked;
        public uint TargetNetId;
        public Vector3 Point;
        // The rope's length when it hooked; it reels in from there (GrappleRope.LengthAfter).
        public float Length;
        // When it starts to reel in and pull, network time, the same on every peer: the moment it hooked, or just before
        // the top of the hop of a player who hooked it standing on a floor. It also tells one hook from another.
        public double PullTime;
        public bool IsPlanted;
        public Vector3 PlantPoint;
        public Vector3 PlantNormal;

        public static GrappleAnchor None => default;

        public GrappleAnchor(uint targetNetId, Vector3 point, float length, double pullTime) {
            IsHooked = true;
            TargetNetId = targetNetId;
            Point = point;
            Length = length;
            PullTime = pullTime;
            IsPlanted = false;
            PlantPoint = Vector3.zero;
            PlantNormal = Vector3.zero;
        }

        public GrappleAnchor WithPlant(Vector3 point, Vector3 normal) {
            GrappleAnchor planted = this;
            planted.IsPlanted = true;
            planted.PlantPoint = point;
            planted.PlantNormal = normal;
            return planted;
        }

        // The same planted rope after a walk over the target: the feet at a new place, the rope perhaps hooked anew.
        public GrappleAnchor WithWalk(Vector3 plantPoint, Vector3 plantNormal, Vector3 hookPoint) {
            GrappleAnchor walked = WithPlant(plantPoint, plantNormal);
            walked.Point = hookPoint;
            return walked;
        }

        public bool IsSameHook(GrappleAnchor other) =>
            IsHooked && other.IsHooked && TargetNetId == other.TargetNetId && PullTime.Equals(other.PullTime);

        public bool Equals(GrappleAnchor other) =>
            IsHooked == other.IsHooked && TargetNetId == other.TargetNetId && Point == other.Point &&
            Mathf.Approximately(Length, other.Length) && PullTime.Equals(other.PullTime) && IsPlanted == other.IsPlanted &&
            PlantPoint == other.PlantPoint && PlantNormal == other.PlantNormal;

        public override bool Equals(object obj) =>
            obj is GrappleAnchor other && Equals(other);

        public override int GetHashCode() =>
            HashCode.Combine(IsHooked, TargetNetId, Point, Length, PullTime, IsPlanted, PlantPoint, PlantNormal);
    }
}
