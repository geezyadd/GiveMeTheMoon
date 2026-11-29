using Features.WeaponModule.Contracts;
using UnityEngine;

namespace Features.PirateModule.Body {
    // Next to each of the pirate's colliders (its limbs, its capsule): a shot that strikes it is reported under the
    // pirate's target id (PirateHealth).
    public sealed class PirateWeaponTargetPart : MonoBehaviour, IWeaponTargetCollider {
        [SerializeField] private PirateHealth _health;

        public ulong TargetId => _health.TargetId;
    }
}
