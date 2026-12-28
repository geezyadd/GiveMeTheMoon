using UnityEngine;

namespace Features.PlaneModule {
    // How a thing flies off an armoured plane: ahead of it and to the side it stands on, tumbling over that side.
    public readonly struct PlaneKnockMotion {
        // Closer to the middle of the plane's way than this, metres, it stands on no side.
        private const float LEAST_ASIDE = 0.1f;

        public readonly Vector3 Velocity;
        // Radians a second.
        public readonly Vector3 Spin;

        public PlaneKnockMotion(Vector3 planeVelocity, Vector3 fromPlane, Vector3 planeRight, PlaneKnockSettings settings) {
            Vector3 way = planeVelocity.normalized;
            Vector3 side = Vector3.ProjectOnPlane(fromPlane, way);
            if (side.magnitude < LEAST_ASIDE)
                side = Vector3.ProjectOnPlane(planeRight, way);

            side.Normalize();
            Velocity = planeVelocity * settings.AheadShare + side * (planeVelocity.magnitude * settings.SideShare);
            Spin = Vector3.Cross(side, way) * (settings.SpinDegreesPerSecond * Mathf.Deg2Rad);
        }
    }
}
