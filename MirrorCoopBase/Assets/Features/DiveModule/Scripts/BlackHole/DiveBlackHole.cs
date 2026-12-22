using System.Collections;
using System.Collections.Generic;
using Features.ExplosionModule;
using Features.ExplosionModule.Configuration;
using Features.WeaponModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.BlackHole {
    // The black hole bomb's hole: where its opening explosion went off, a hole is seen on every peer for a while; the
    // server sets off a swirling pull there again and again (the explosion wave drags rocks, items and ragdolls in and
    // round on every peer) and grinds the rocks that reach its core.
    public sealed class DiveBlackHole : NetworkBehaviour {
        [Tooltip("The explosion the black hole bomb's projectile sets off; only this one opens a hole.")]
        [SerializeField] private ExplosionPreset _openingPreset;
        [Tooltip("The swirling pull set off again and again while the hole is open.")]
        [SerializeField] private ExplosionPreset _pullPreset;
        [Tooltip("The hole's look, made on every peer and removed when it closes.")]
        [SerializeField] private GameObject _viewPrefab;
        [Tooltip("How long the hole stays open, seconds.")]
        [SerializeField, Min(0.1f)] private float _openSeconds = 4f;
        [Tooltip("How often the pull is set off and the core grinds, seconds.")]
        [SerializeField, Min(0.05f)] private float _tickSeconds = 0.35f;
        [Tooltip("Rocks whose centre is this close to the hole are ground, meters.")]
        [SerializeField, Min(0f)] private float _coreRadius = 5f;
        [Tooltip("The damage the core does to each rock in it every tick.")]
        [SerializeField, Min(0f)] private float _grindDamage = 35f;
        [Tooltip("The rocks within the pull's radius are led in to the hole at this speed, m/s (the server moves them).")]
        [SerializeField, Min(0f)] private float _rockPullSpeed = 14f;
        [Tooltip("And round it at this speed, m/s.")]
        [SerializeField, Min(0f)] private float _rockSwirlSpeed = 6f;
        [Tooltip("How fast a rock's velocity turns to the pull's, per second.")]
        [SerializeField, Min(0f)] private float _rockGrip = 4f;

        private readonly List<DiveAsteroidHealth> _inCore = new();
        private readonly List<DiveAsteroidHealth> _pulled = new();
        private Vector3 _center;
        private float _openUntil;
        private IExplosionService _explosions;
        private DiveRockRegistry _rocks;
        private FarRocks.DiveFarRockWaker _farRocks;

        [Inject]
        private void InjectDependencies(IExplosionService explosions, DiveRockRegistry rocks,
            FarRocks.DiveFarRockWaker farRocks) {
            _farRocks = farRocks;
            _explosions = explosions;
            _rocks = rocks;
        }

        public override void OnStartServer() =>
            _explosions.ServerExploded += OnServerExploded;

        public override void OnStopServer() =>
            _explosions.ServerExploded -= OnServerExploded;

        private void OnServerExploded(Vector3 center, ExplosionPreset preset) {
            if (preset != _openingPreset)
                return;

            _farRocks.ServerKeepAwake(center, _pullPreset.Radius, _openSeconds + 1f);
            RpcOpen(center);
            _center = center;
            _openUntil = Time.time + _openSeconds;
            StartCoroutine(KeepOpen(center));
        }

        private IEnumerator KeepOpen(Vector3 center) {
            WaitForSeconds tick = new(_tickSeconds);
            for (float open = 0f; open < _openSeconds; open += _tickSeconds) {
                _explosions.ServerExplode(center, _pullPreset, showsEffect: false);
                Grind(center);
                yield return tick;
            }
        }

        // The rocks are the server's bodies and their drift dies down fast, so the server leads them in itself.
        private void FixedUpdate() {
            if (isServer == false || Time.time >= _openUntil)
                return;

            _pulled.Clear();
            Binding.DiveBindingRule.CollectInReach(_rocks.Rocks, _center, _pullPreset.Radius, _pulled);
            float blend = 1f - Mathf.Exp(-_rockGrip * Time.fixedDeltaTime);
            for (int i = 0; i < _pulled.Count; i++) {
                if (_pulled[i].TryGetComponent(out Rigidbody body) == false || body.isKinematic)
                    continue;

                Vector3 wanted = DiveBlackHolePull.VelocityAt(body.position - _center, body.linearVelocity, _rockPullSpeed, _rockSwirlSpeed);
                body.linearVelocity = Vector3.Lerp(body.linearVelocity, wanted, blend);
            }
        }

        private void Grind(Vector3 center) {
            _inCore.Clear();
            Binding.DiveBindingRule.CollectInReach(_rocks.Rocks, center, _coreRadius, _inCore);
            for (int i = 0; i < _inCore.Count; i++) {
                DiveAsteroidHealth rock = _inCore[i];
                Vector3 point = rock.transform.position;
                rock.ServerReceiveHit(new WeaponHit(rock.TargetId, point, (center - point).normalized, _grindDamage,
                    default, "black-hole"));
            }
        }

        [ClientRpc]
        private void RpcOpen(Vector3 center) {
            if (_viewPrefab != null)
                Destroy(Instantiate(_viewPrefab, center, Quaternion.identity), _openSeconds);
        }
    }
}
