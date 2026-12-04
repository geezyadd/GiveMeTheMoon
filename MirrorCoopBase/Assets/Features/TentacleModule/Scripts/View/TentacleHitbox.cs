using System;
using Features.WeaponModule.Contracts;
using UnityEngine;

namespace Features.TentacleModule.Scripts.View {
    // One physical segment's collider as a weapon target (layer FieldRock, like the field rocks and meteors). The same
    // collider is solid: players bump into it and push it. Disarmed when the tentacle lets go: it no longer collides.
    // A shot striking it is told on every peer that fires or replays it (Struck): a tentacle the server does not know
    // (a lobby stand's) counts its hits from that.
    public sealed class TentacleHitbox : MonoBehaviour, IWeaponTargetCollider, IWeaponImpactFeedback {
        [SerializeField] private Collider _collider;

        public ulong TargetId { get; private set; }

        public event Action Struck;

        public void Arm(ulong targetId) {
            TargetId = targetId;
            _collider.enabled = true;
        }

        public void Disarm() {
            TargetId = 0;
            _collider.enabled = false;
        }

        public void PresentImpact(Vector3 point, Vector3 normal) =>
            Struck?.Invoke();
    }
}
