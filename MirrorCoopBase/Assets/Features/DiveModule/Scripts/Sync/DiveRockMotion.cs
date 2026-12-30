using UnityEngine;

namespace Features.DiveModule.Sync {
    // Where a rock is and how it moves at one moment of the server's time. Any later pose follows from it as long as
    // nothing touches the rock: it flies straight and turns evenly.
    public readonly struct DiveRockMotion {
        public DiveRockMotion(double time, Vector3 position, Quaternion rotation, Vector3 velocity, Vector3 spin) {
            Time = time;
            Position = position;
            Rotation = rotation;
            Velocity = velocity;
            Spin = spin;
        }

        public double Time { get; }
        public Vector3 Position { get; }
        public Quaternion Rotation { get; }
        public Vector3 Velocity { get; }
        // Around the world's axes, radians a second.
        public Vector3 Spin { get; }

        public bool IsStill => Velocity == Vector3.zero && Spin == Vector3.zero;

        // The pose at a moment; before the motion's own moment it is the pose it starts from.
        public Pose At(double time) {
            float seconds = Mathf.Max((float)(time - Time), 0f);
            float degrees = Spin.magnitude * Mathf.Rad2Deg * seconds;
            return new Pose(Position + Velocity * seconds, Quaternion.AngleAxis(degrees, Spin) * Rotation);
        }

        // How far apart two poses put the surface of a rock of this radius, metres at most.
        public static float SurfaceError(in Pose a, in Pose b, float radius) =>
            Vector3.Distance(a.position, b.position)
            + Quaternion.Angle(a.rotation, b.rotation) * Mathf.Deg2Rad * radius;
    }
}
