using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // One flight, as it goes over the network: when it began and its straight way.
    public struct YellowPlanePass {
        // Network time; 0: it has not flown yet.
        public double StartTime;
        public Vector3 From;
        public Vector3 To;

        public bool IsOn => StartTime > 0d;

        public float Length => Vector3.Distance(From, To);

        // It rocks from wing to wing as it flies.
        public Pose PoseAt(float seconds, YellowPlaneSettings settings) {
            float sway = Mathf.Sin(seconds / settings.SwaySeconds * 2f * Mathf.PI) * settings.SwayDegrees;
            return new Pose(Vector3.MoveTowards(From, To, seconds * settings.Speed),
                Quaternion.LookRotation(To - From) * Quaternion.Euler(0f, 0f, sway));
        }
    }
}
