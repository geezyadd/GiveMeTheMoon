using UnityEngine;

namespace Features.MeteorModule.Scripts.Core {
    // One meteor of a shower as every peer flies it: a straight line from the start point at the velocity, from the
    // launch time (network time, seconds) on. Public fields: it travels inside a network message.
    public struct MeteorLaunch {
        public Vector3 Start;
        public Vector3 Velocity;
        public double LaunchTime;
        public MeteorSize Size;

        public MeteorLaunch(Vector3 start, Vector3 velocity, double launchTime, MeteorSize size) {
            Start = start;
            Velocity = velocity;
            LaunchTime = launchTime;
            Size = size;
        }

        public Vector3 PositionAt(double time) =>
            Start + Velocity * (float)(time - LaunchTime);
    }
}
