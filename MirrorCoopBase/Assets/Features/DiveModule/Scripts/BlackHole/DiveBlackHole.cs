using System.Collections;
using System.Collections.Generic;
using Features.ExplosionModule;
using Features.ExplosionModule.Configuration;
using Features.ExplosionModule.Contracts;
using Features.DiveModule.Binding;
using Features.DiveModule.Leading;
using Features.UpgradeModule;
using Features.WeaponModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.BlackHole {
    // The black hole bomb's hole: where its opening explosion went off, a hole is seen on every peer for a while; the
    // server sets off a swirling pull there again and again (the explosion wave drags items and ragdolls in and round on
    // every peer), leads the rocks round it (DiveBlackHoleCatch) and grinds those that reach its core. How far it reaches
    // and how hard it grinds are the thrower's upgrades.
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
        [Tooltip("Rocks whose centre is this close to the hole are ground, meters; for a hole of the size Size One Meters.")]
        [SerializeField, Min(0f)] private float _coreRadius = 5f;
        [Tooltip("The reach the hole's look and Core Radius are made for, metres; both grow with the reach.")]
        [SerializeField, Min(1f)] private float _sizeOneMeters = 18f;
        [Tooltip("How far it pulls rocks in from, metres; its look and core grow with it. The wave that drags items and " +
            "crewmates keeps the pull explosion's own radius.")]
        [SerializeField] private UpgradeDefinition _radiusUpgrade;
        [Tooltip("The damage the core does to each rock in it every tick.")]
        [SerializeField] private UpgradeDefinition _damageUpgrade;
        [Tooltip("How the rocks the pull touches swirl round the hole (the server moves them).")]
        [SerializeField] private DiveBlackHoleSwirl _swirl = new();

        private readonly List<DiveAsteroidHealth> _inCore = new();
        private readonly List<DiveBlackHoleCatch> _catches = new();
        // The rocks some hole holds: two holes never lead the same one.
        private readonly HashSet<Rigidbody> _taken = new();
        private readonly DiveBlackHoleShaderFeed _shaderFeed = new();
        private IExplosionService _explosions;
        private DiveRockRegistry _rocks;
        private FarRocks.DiveFarRockWaker _farRocks;
        private IExplosionReceiverRegistry _receivers;

        public DiveBlackHoleSwirl Swirl => _swirl;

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

        private void OnServerExploded(Vector3 center, ExplosionPreset preset, uint throwerNetId) {
            if (_openingPreset.IsSameAs(preset) == false)
                return;

            DiveBlackHoleStrength strength = new(DiveThrowerUpgrades.ValueOf(_radiusUpgrade, throwerNetId),
                DiveThrowerUpgrades.ValueOf(_damageUpgrade, throwerNetId));
            ServerShow(center, strength, 0f);
            // Before the opening's own wave starts, so it does not throw the rocks.
            ServerPull(center, strength);
        }

        // The hole opens on every peer; it stays open for as long as it pulls, which begins this many seconds later.
        [Server]
        public void ServerShow(Vector3 center, DiveBlackHoleStrength strength, float secondsToPull) =>
            RpcOpen(center, secondsToPull + _openSeconds, SizeOf(strength));

        // It pulls and grinds from now on. burst: how it throws the rocks out, burstDelay seconds after it began to close.
        [Server]
        public void ServerPull(Vector3 center, DiveBlackHoleStrength strength, DiveBindingSlamShape burst = null,
            float burstDelay = 0f) {
            _farRocks.ServerKeepAwake(center, strength.Reach, _openSeconds + 1f);
            float core = _coreRadius * SizeOf(strength);
            DiveBlackHoleCatch held = new(center, strength.Reach, core * CORE_SHARE, _openSeconds + burstDelay, _swirl,
                _receivers, burst);
            held.CatchNew(_rocks.Rocks, _taken);
            _catches.Add(held);
            StartCoroutine(KeepOpen(center, core, strength.Damage));
        }

        // Times the hole its look is made for.
        private float SizeOf(DiveBlackHoleStrength strength) =>
            strength.Reach / _sizeOneMeters;

        private IEnumerator KeepOpen(Vector3 center, float core, float damage) {
            WaitForSeconds tick = new(_tickSeconds);
            for (float open = 0f; open < _openSeconds; open += _tickSeconds) {
                _explosions.ServerExplode(center, _pullPreset, showsEffect: false);
                Grind(center, core, damage);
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

        private void Grind(Vector3 center, float core, float damage) {
            _inCore.Clear();
            DiveBindingRule.CollectInReach(_rocks.Rocks, center, core, _inCore);
            for (int i = 0; i < _inCore.Count; i++) {
                DiveAsteroidHealth rock = _inCore[i];
                Vector3 point = rock.transform.position;
                rock.ServerReceiveHit(new WeaponHit(rock.TargetId, point, (center - point).normalized, damage,
                    default, "black-hole"));
            }
        }

        [ClientRpc]
        private void RpcOpen(Vector3 center, float openSeconds, float size) {
            if (_viewPrefab == null)
                return;

            DiveBlackHoleView view = Instantiate(_viewPrefab, center, Quaternion.identity).GetComponent<DiveBlackHoleView>();
            view.Open(openSeconds, size);
            _shaderFeed.Add(view);
        }

        // After the views' own Update.
        private void LateUpdate() =>
            _shaderFeed.Push();
    }
}
