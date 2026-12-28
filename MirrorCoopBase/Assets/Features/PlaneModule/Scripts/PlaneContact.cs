using UnityEngine;

namespace Features.PlaneModule {
    // The plane in flight touched something.
    public readonly struct PlaneContact {
        // False while it keeps touching the same thing.
        public readonly bool IsNew;
        public readonly Collider Own;
        public readonly Collider Other;
        public readonly Vector3 Point;
        // Out of the surface, toward the plane.
        public readonly Vector3 Normal;
        // How fast it flew, metres a second.
        public readonly float Speed;
        // How fast it flew straight at the surface, metres a second.
        public readonly float DirectSpeed;

        public PlaneContact(bool isNew, Collider own, Collider other, Vector3 point, Vector3 normal, Vector3 velocity) {
            IsNew = isNew;
            Own = own;
            Other = other;
            Point = point;
            Normal = normal;
            Speed = velocity.magnitude;
            DirectSpeed = Mathf.Abs(Vector3.Dot(velocity, normal));
        }
    }
}
