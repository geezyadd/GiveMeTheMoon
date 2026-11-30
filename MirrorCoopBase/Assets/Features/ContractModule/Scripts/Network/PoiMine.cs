using Features.ExplosionModule;
using Features.ExplosionModule.Configuration;
using Features.PlayerLifeModule.Scripts;
using Features.TargetModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Network {
    // A trap on a point's platform: on the server, once a player (a hittable target that is simulated, so not dead; not a pirate)
    // comes near, it sets off its explosion and is gone. The server spawns it through the container (its services are
    // injected there); a client only shows it.
    public sealed class PoiMine : MonoBehaviour {
        [SerializeField] private ExplosionPreset _preset;
        [Tooltip("Goes off when a player's head is this close to the mine on the ground plane, m.")]
        [SerializeField, Min(0.1f)] private float _triggerRadius = 2.5f;
        [Tooltip("...and at most this high above the mine, m (the scaled-up player's head is about 4 m up).")]
        [SerializeField, Min(0.1f)] private float _triggerHeight = 6f;
        [Tooltip("The explosion's centre, above the mine's pivot, m.")]
        [SerializeField] private float _centerHeight = 0.3f;

        [Inject] private IExplosionService _explosionService;
        [Inject] private TargetRegistry _targetRegistry;

        private bool _hasGoneOff;

        private void FixedUpdate() {
            if (NetworkServer.active == false || _hasGoneOff || _explosionService == null || _preset == null)
                return;

            if (IsPlayerNear() == false)
                return;

            _hasGoneOff = true;
            _explosionService.ServerExplode(transform.position + Vector3.up * _centerHeight, _preset);
            NetworkServer.Destroy(gameObject);
        }

        private bool IsPlayerNear() {
            float radiusSquared = _triggerRadius * _triggerRadius;
            foreach (Target target in _targetRegistry.Targets) {
                if (target == null || target.Is(TargetKind.Hittable) == false || target.IsAvailable == false
                    || target.TryGetComponent(out PlayerLifeBody _) == false)
                    continue;

                Vector3 offset = target.AimPoint.position - transform.position;
                float height = offset.y;
                offset.y = 0f;
                if (offset.sqrMagnitude <= radiusSquared && height >= 0f && height <= _triggerHeight)
                    return true;
            }

            return false;
        }
    }
}
