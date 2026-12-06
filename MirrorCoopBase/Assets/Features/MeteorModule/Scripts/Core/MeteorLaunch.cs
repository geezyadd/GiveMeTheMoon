using UnityEngine;

namespace Features.MeteorModule.Scripts.Core {
    // One meteor of a shower as every peer flies it: a straight line from the start point at the velocity, from the
    // launch time (network time, seconds) on, reaching its aim point after the flight seconds. Public fields: it travels
    // inside a network message.
    public struct MeteorLaunch {
        public Vector3 Start;
        public Vector3 Velocity;
        public double LaunchTime;
        public MeteorSize Size;
        public float FlightSeconds;

        public MeteorLaunch(Vector3 start, Vector3 velocity, double launchTime, MeteorSize size, float flightSeconds = 0f) {
            Start = start;
            Velocity = velocity;
            LaunchTime = launchTime;
            Size = size;
            FlightSeconds = flightSeconds;
        }

        public Vector3 PositionAt(double time) =>
            Start + Velocity * (float)(time - LaunchTime);
    }
}
