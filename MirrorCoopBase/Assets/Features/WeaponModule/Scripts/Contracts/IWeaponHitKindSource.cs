using UnityEngine;

namespace Features.WeaponModule.Contracts {
    // An impact feedback of a target that is not the same everywhere: it tells what a hit at the point means. Asked on
    // the shooter's peer only to show it; the server decides the damage by itself.
    public interface IWeaponHitKindSource {
        public WeaponHitKind HitKindAt(Vector3 point);
    }
}
