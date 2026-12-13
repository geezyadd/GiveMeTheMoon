using Features.WeaponModule.Contracts;
using UnityEngine;

namespace Features.DiveModule {
    // Next to the asteroid's rock collider: a shot or a hammer blow that strikes it is reported under the asteroid's
    // target id.
    public sealed class DiveAsteroidHitbox : MonoBehaviour, IWeaponTargetCollider {
        [SerializeField] private DiveAsteroidHealth _health;

        public ulong TargetId => _health.TargetId;
    }
}
