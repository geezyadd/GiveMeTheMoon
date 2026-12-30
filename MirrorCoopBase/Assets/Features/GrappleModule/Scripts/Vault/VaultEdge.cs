using UnityEngine;

namespace Features.GrappleModule {
    // A place on a platform's edge a player can fly up over: the edge, the way in from it (flat) and the floor's height.
    public readonly struct VaultEdge {
        public readonly Vector3 Point;
        public readonly Vector3 Inward;
        public readonly float FloorHeight;

        public VaultEdge(Vector3 point, Vector3 inward, float floorHeight) {
            Point = point;
            Inward = inward;
            FloorHeight = floorHeight;
        }

        // At the height over the floor, this far in from the edge (negative: outside it).
        public Vector3 At(float inset, float height) {
            Vector3 place = Point + Inward * inset;
            place.y = FloorHeight + height;
            return place;
        }
    }
}
