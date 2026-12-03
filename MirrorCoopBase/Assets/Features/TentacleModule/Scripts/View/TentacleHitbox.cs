using Features.WeaponModule.Contracts;
using UnityEngine;

namespace Features.TentacleModule.Scripts.View {
    // A trigger on one of the tentacle's bones (layer FieldRock, like the field rocks and meteors) a weapon ray strikes.
    public sealed class TentacleHitbox : MonoBehaviour, IWeaponTargetCollider {
        [SerializeField] private Collider _collider;

        public ulong TargetId { get; private set; }

        public void Arm(ulong targetId) {
            TargetId = targetId;
            _collider.enabled = true;
        }

        public void Disarm() {
            TargetId = 0;
            _collider.enabled = false;
        }
    }
}
