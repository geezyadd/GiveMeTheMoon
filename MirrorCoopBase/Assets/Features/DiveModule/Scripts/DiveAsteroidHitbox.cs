using Features.WeaponModule.Contracts;
using UnityEngine;

namespace Features.DiveModule {
    // Next to the asteroid's rock collider: a shot or a hammer blow that strikes it is reported under the asteroid's
    // target id, and a strike on a vein shows it.
    public sealed class DiveAsteroidHitbox : MonoBehaviour, IWeaponTargetCollider, IWeaponImpactFeedback, IWeaponHitKindSource {
        [SerializeField] private DiveAsteroidHealth _health;

        public ulong TargetId => _health.TargetId;

        public WeaponHitKind HitKindAt(Vector3 point) =>
            _health.HitKindAt(point);

        public void PresentImpact(Vector3 point, Vector3 normal) =>
            _health.PresentImpact(point, normal);
    }
}
