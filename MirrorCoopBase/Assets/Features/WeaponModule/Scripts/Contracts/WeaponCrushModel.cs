using System;
using Features.NetworkModelModule.Scripts;

namespace Features.WeaponModule.Contracts {
    // Server: a hit took its share of the target's whole durability because that was more than its damage. Who shot and
    // how much air it burns, seconds; the air module takes it from that player's tank.
    public sealed class WeaponCrushModel {
        public event Action<PlayerKey, float> Crushed;

        public void Report(PlayerKey shooter, float airSeconds) =>
            Crushed?.Invoke(shooter, airSeconds);
    }
}
