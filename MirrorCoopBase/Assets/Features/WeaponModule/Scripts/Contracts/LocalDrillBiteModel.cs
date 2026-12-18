using System;
using UnityEngine;

namespace Features.WeaponModule.Contracts {
    // The local player's drill: every bite into something (where it bit and the struck surface's normal). Other
    // modules react to the drill touching a surface (the grapple's reaction to a rock the player broke). Local.
    public sealed class LocalDrillBiteModel {
        public event Action<Vector3, Vector3> Bitten;

        public void Report(Vector3 point, Vector3 normal) =>
            Bitten?.Invoke(point, normal);
    }
}
