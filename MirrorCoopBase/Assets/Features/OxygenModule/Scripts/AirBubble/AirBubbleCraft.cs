using System;
using UnityEngine;

namespace Features.OxygenModule.Scripts {
    // Something big that flies through the bubble of air (the trader's van): it makes one wave when it touches the
    // surface and one when all of it is through.
    [Serializable]
    public struct AirBubbleCraft {
        public Transform Craft;
        [Tooltip("From its middle to its end, meters.")]
        [Min(0f)] public float Radius;
        [Tooltip("How strong its wave is; a player's is 0.5 to 1.2.")]
        [Min(0f)] public float Strength;
    }
}
