using System.Collections;
using System.Collections.Generic;
using Features.ExplosionModule;
using Features.ExplosionModule.Configuration;
using Features.ExplosionModule.Contracts;
using Features.WeaponModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.BlackHole {
    // The black hole bomb's hole: where its opening explosion went off, a hole is seen on every peer for a while; the
    // server sets off a swirling pull there again and again (the explosion wave drags items and ragdolls in and round on
    // every peer), leads the rocks round it (DiveBlackHoleCatch) and grinds those that reach its core.
    public sealed class DiveBlackHole : NetworkBehaviour {
        // The rocks end up well inside the core, or it would not grind them.
        private const float CORE_SHARE = 0.85f;

        [Tooltip("The explosion the black hole bomb's projectile sets off; only this one opens a hole.")]
        [SerializeField] private ExplosionPreset _openingPreset;
        [Tooltip("The swirling pull set off again and again while the hole is open.")]
        [SerializeField] private ExplosionPreset _pullPreset;
        [Tooltip("The hole's look (a DiveBlackHoleView), made on every peer; it closes and removes itself.")]
        [SerializeField] private GameObject _viewPrefab;
        [Tooltip("How long the hole stays open, seconds.")]
        [SerializeField, Min(0.1f)] private float _openSeconds = 4f;
        [Tooltip("How often the pull is set off and the core grinds, seconds.")]
        [SerializeField, Min(0.05f)] private float _tickSeconds = 0.35f;
        [Tooltip("Rocks whose centre is this close to the hole are ground, meters.")]
        [SerializeField, Min(0f)] private float _coreRadius = 5f;
        [Tooltip("The damage the core does to each rock in it every tick.")]
        [SerializeField, Min(0f)] private float _grindDamage = 35f;
        [Tooltip("How the rocks the pull touches swirl round the hole (the server moves them).")]
        [SerializeField] private DiveBlackHoleSwirl _swirl = new();

        private readonly List<DiveAsteroidHealth> _inCore = new();
        private readonly List<DiveBlackHoleCatch> _catches = new();
        // The rocks some hole holds: two holes never lead the same one.
        private readonly HashSet<Rigidbody> _taken = new();
        private IExplosionService _explosions;
        private DiveRockRegistry _rocks;
        private FarRocks.DiveFarRockWaker _farRocks;
        private IExplosionReceiverRegistry _receivers;

        [Inject]
        private void InjectDependencies(IExplosionService explosions, DiveRockRegistry rocks,
            FarRocks.DiveFarRockWaker farRocks, IExplosionReceiverRegistry receivers) {
            _receivers = receivers;
            _farRocks = farRocks;
            _explosions = explosions;
            _rocks = rocks;
        }

        public override void OnStartServer() =>
            _explosions.ServerExploded += OnServerExploded;

        public override void OnStopServer() {
            _explosions.ServerExploded -= OnServerExploded;
            foreach (DiveBlackHoleCatch held in _catches)
                held.LetGo(_taken);
            _catches.Clear();
        }

        private void OnServerExploded(Vector3 center, ExplosionPreset preset) {
            if (preset != _openingPreset)
                return;

            _farRocks.ServerKeepAwake(center, _pullPreset.Radius, _openSeconds + 1f);
            RpcOpen(center);
            // Before the opening's own wave starts, so it does not throw the rocks.
            DiveBlackHoleCatch held = new(center, _pullPreset.Radius, _coreRadius * CORE_SHARE, _openSeconds, _swirl, _receivers);
            held.CatchNew(_rocks.Rocks, _taken);
            _catches.Add(held);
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

        private void FixedUpdate() {
            if (isServer == false)
                return;

            for (int i = _catches.Count - 1; i >= 0; i--) {
                _catches[i].Step(_rocks.Rocks, _taken, Time.fixedDeltaTime);
                if (_catches[i].IsOver == false)
                    continue;

                _catches[i].LetGo(_taken);
                _catches.RemoveAt(i);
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
                Instantiate(_viewPrefab, center, Quaternion.identity).GetComponent<DiveBlackHoleView>().Open(_openSeconds);
        }
    }
}
