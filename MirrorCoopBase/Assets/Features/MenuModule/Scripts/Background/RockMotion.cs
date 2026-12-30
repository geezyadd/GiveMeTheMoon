using UnityEngine;

namespace Features.MenuModule.Scripts.Background {
    // How one rock behind the menu moves: where it hangs, how it is turned at the start, its spin and its sway.
    public readonly struct RockMotion {
        public readonly Vector3 Spot;
        public readonly Quaternion Facing;
        public readonly Vector3 SpinAxis;
        public readonly float SpinDegreesPerSecond;
        public readonly Vector3 Sway;
        public readonly float SwayRadiansPerSecond;
        public readonly float SwayPhase;

        public RockMotion(Vector3 spot, Quaternion facing, Vector3 spinAxis, float spinDegreesPerSecond, Vector3 sway,
            float swayRadiansPerSecond, float swayPhase) {
            Spot = spot;
            Facing = facing;
            SpinAxis = spinAxis;
            SpinDegreesPerSecond = spinDegreesPerSecond;
            Sway = sway;
            SwayRadiansPerSecond = swayRadiansPerSecond;
            SwayPhase = swayPhase;
        }
    }
}
