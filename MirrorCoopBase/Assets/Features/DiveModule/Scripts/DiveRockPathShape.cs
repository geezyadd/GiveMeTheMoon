using System;
using UnityEngine;

namespace Features.DiveModule {
    // How the path of rocks runs: how far apart the rocks are and how far it winds off the straight line.
    [Serializable]
    public struct DiveRockPathShape {
        [Tooltip("From one rock to the next along the straight line, metres: a random one in this range. The scene's fog " +
            "hides a rock past about 200 m, so the next two should be nearer than that.")]
        public Vector2 Gap;
        [Tooltip("How far the path winds to the sides, metres.")]
        [Min(0f)] public float SideSway;
        [Tooltip("The length of one full wind to both sides, metres.")]
        [Min(1f)] public float SideSwayLength;
        [Tooltip("How far the path winds up and down, metres.")]
        [Min(0f)] public float HeightSway;
        [Min(1f)] public float HeightSwayLength;
        [Tooltip("The winding grows from nothing over this much of the path at each end, metres.")]
        [Min(1f)] public float StraightEnd;
    }
}
