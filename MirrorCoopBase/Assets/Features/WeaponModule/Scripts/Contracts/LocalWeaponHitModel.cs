using System;

namespace Features.WeaponModule.Contracts {
    // Every hit of the local player's weapon on something that takes damage, for the mark round the crosshair. Local.
    public sealed class LocalWeaponHitModel {
        public event Action<WeaponHitKind> Hit;

        public void Report(WeaponHitKind kind) {
            if (kind != WeaponHitKind.None)
                Hit?.Invoke(kind);
        }
    }
}
