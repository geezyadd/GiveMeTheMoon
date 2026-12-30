using System;

namespace Features.DiveModule {
    // Every dive rock that bursts on this peer. Reactions near the break (the local player's jolt, recoil and hit stop)
    // and the crystals that fly out of it listen to it. Local.
    public sealed class DiveRockBreakModel {
        public event Action<DiveRockBreak> Broke;

        public void Report(in DiveRockBreak rockBreak) =>
            Broke?.Invoke(rockBreak);
    }
}
