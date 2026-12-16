using System;
using UnityEngine;

namespace Features.WeaponModule.Contracts {
    // The local player's drill biting into something: where it bit and the struck surface's normal, on each bite.
    // Other modules react to the drill touching a surface (the grapple plants the player's feet on its rock). Local.
    public sealed class LocalDrillBiteModel {
        public event Action<Vector3, Vector3> Bitten;

        public void Report(Vector3 point, Vector3 normal) =>
            Bitten?.Invoke(point, normal);
    }
}
