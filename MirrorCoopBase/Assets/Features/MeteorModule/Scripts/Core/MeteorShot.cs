using UnityEngine;

namespace Features.MeteorModule.Scripts.Core {
    // One meteor of a planned shower before it flies: when it launches, its size, the side it comes from (unit, from
    // the ship towards the meteor) and how far from the predicted ship it is aimed (zero = straight at the ship). Its
    // line is worked out only at the launch, from the ship's pose and velocity then.
    public readonly struct MeteorShot {
        public double LaunchTime { get; }
        public MeteorSize Size { get; }
        public Vector3 From { get; }
        public Vector3 AimOffset { get; }

        public MeteorShot(double launchTime, MeteorSize size, Vector3 from, Vector3 aimOffset) {
            LaunchTime = launchTime;
            Size = size;
            From = from;
            AimOffset = aimOffset;
        }
    }
}
