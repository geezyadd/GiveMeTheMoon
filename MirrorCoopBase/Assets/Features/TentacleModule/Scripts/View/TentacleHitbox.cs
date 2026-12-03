using Features.WeaponModule.Contracts;
using UnityEngine;

namespace Features.TentacleModule.Scripts.View {
    // One physical segment's collider as a weapon target (layer FieldRock, like the field rocks and meteors). The same
    // collider is solid: players bump into it and push it. Disarmed when the tentacle lets go: it no longer collides.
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
