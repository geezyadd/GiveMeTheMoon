using System;
using UnityEngine;

namespace Features.GrappleModule {
    // Where a player's rope is hooked, synced as a whole. With no target the point is in world space, otherwise in
    // the target's local space, so the hook rides with what it is on. A rope on a target may also have the player's
    // feet planted on that target (the drill bit it): the point and the surface's normal, in the target's local space.
    [Serializable]
    public struct GrappleAnchor : IEquatable<GrappleAnchor> {
        public const uint NO_TARGET = 0;

        public bool IsHooked;
        public uint TargetNetId;
        public Vector3 Point;
        // The rope's length when it hooked; it reels in from there (GrappleRope.LengthAfter).
        public float Length;
        // When it hooked, network time, the same on every peer.
        public double HookTime;
        public bool IsPlanted;
        public Vector3 PlantPoint;
        public Vector3 PlantNormal;

        public static GrappleAnchor None => default;

        public GrappleAnchor(uint targetNetId, Vector3 point, float length, double hookTime) {
            IsHooked = true;
            TargetNetId = targetNetId;
            Point = point;
            Length = length;
            HookTime = hookTime;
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
            IsHooked && other.IsHooked && TargetNetId == other.TargetNetId && HookTime.Equals(other.HookTime);

        public bool Equals(GrappleAnchor other) =>
            IsHooked == other.IsHooked && TargetNetId == other.TargetNetId && Point == other.Point &&
            Mathf.Approximately(Length, other.Length) && HookTime.Equals(other.HookTime) && IsPlanted == other.IsPlanted &&
            PlantPoint == other.PlantPoint && PlantNormal == other.PlantNormal;

        public override bool Equals(object obj) =>
            obj is GrappleAnchor other && Equals(other);

        public override int GetHashCode() =>
            HashCode.Combine(IsHooked, TargetNetId, Point, Length, HookTime, IsPlanted, PlantPoint, PlantNormal);
    }
}
