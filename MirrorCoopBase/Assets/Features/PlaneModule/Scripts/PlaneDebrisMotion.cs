using UnityEngine;

namespace Features.PlaneModule {
    // How a torn off part flies: on by its speed, losing it slowly, and off whatever it meets on its way.
    public sealed class PlaneDebrisMotion {
        private const float Radius = 0.6f;
        private const float BounceShare = 0.4f;

        private readonly float _slowDownPerSecond;
        private readonly LayerMask _solid;

        public Vector3 Velocity { get; private set; }
        // Degrees a second around the world's axes.
        public Vector3 Tumble { get; private set; }

        public PlaneDebrisMotion(Vector3 velocity, Vector3 tumble, float slowDownPerSecond, LayerMask solid) {
            Velocity = velocity;
            Tumble = tumble;
            _slowDownPerSecond = slowDownPerSecond;
            _solid = solid;
        }

        // How far it goes in this time, with its middle here now.
        public Vector3 Step(Vector3 center, float deltaTime) {
            Vector3 way = Velocity * deltaTime;
            // The cast does not see what it already begins in, so a part torn off at a rock gets out of it.
            if (Physics.SphereCast(center, Radius, way.normalized, out RaycastHit hit, way.magnitude, _solid, QueryTriggerInteraction.Ignore)
                && hit.collider.GetComponentInParent<PlaneVehicle>() == null) {
                way = way.normalized * hit.distance;
                Velocity = Vector3.Reflect(Velocity, hit.normal) * BounceShare;
                Tumble = Vector3.Reflect(Tumble, hit.normal) * BounceShare;
            }

            Velocity *= Mathf.Exp(-_slowDownPerSecond * deltaTime);
            return way;
        }
    }
}
