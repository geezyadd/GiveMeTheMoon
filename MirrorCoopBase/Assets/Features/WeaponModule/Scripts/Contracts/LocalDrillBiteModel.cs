using System;
using UnityEngine;

namespace Features.WeaponModule.Contracts {
    // The local player's drill: every shot it fires (the ray's origin and direction, whatever it reaches) and every
    // bite into something (where it bit and the struck surface's normal). Other modules react to the drill pointed at
    // or touching a surface (the grapple plants the player's feet on its rock). Local.
    public sealed class LocalDrillBiteModel {
        public event Action<Vector3, Vector3> Fired;
        public event Action<Vector3, Vector3> Bitten;

        public void ReportShot(Vector3 origin, Vector3 direction) =>
            Fired?.Invoke(origin, direction);

        public void Report(Vector3 point, Vector3 normal) =>
            Bitten?.Invoke(point, normal);
    }
}
