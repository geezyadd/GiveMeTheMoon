using UnityEngine;

namespace Features.PlaneModule {
    // The plane in flight touched something.
    public readonly struct PlaneContact {
        public readonly Collider Own;
        public readonly Collider Other;
        public readonly Vector3 Point;
        // How fast it flew straight at the surface, metres a second.
        public readonly float DirectSpeed;

        public PlaneContact(Collider own, Collider other, Vector3 point, float directSpeed) {
            Own = own;
            Other = other;
            Point = point;
            DirectSpeed = directSpeed;
        }
    }
}
