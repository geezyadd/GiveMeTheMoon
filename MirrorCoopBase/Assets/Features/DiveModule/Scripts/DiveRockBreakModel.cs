using System;
using UnityEngine;

namespace Features.DiveModule {
    // Every dive rock that bursts on this peer: where (the middle of its rock) and how big (its widest size, metres).
    // Reactions near the break (the local player's jolt, recoil and hit stop) listen to it. Local.
    public sealed class DiveRockBreakModel {
        public event Action<Vector3, float> Broke;

        public void Report(Vector3 point, float size) =>
            Broke?.Invoke(point, size);
    }
}
