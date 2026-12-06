using Features.WeaponModule.Contracts;
using UnityEngine;

namespace Features.WatcherModule.Body {
    // Next to the watcher's trigger collider (layer FieldRock, which every weapon strikes): a shot that strikes it is
    // reported under the watcher's target id.
    public sealed class WatcherHitbox : MonoBehaviour, IWeaponTargetCollider {
        [SerializeField] private WatcherHealth _health;

        public ulong TargetId => _health.TargetId;
    }
}
