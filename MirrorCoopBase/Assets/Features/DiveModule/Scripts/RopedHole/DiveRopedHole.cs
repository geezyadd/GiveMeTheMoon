using System.Collections.Generic;
using Features.DiveModule.Binding;
using Features.DiveModule.BlackHole;
using Features.DiveModule.FarRocks;
using Features.ExplosionModule;
using Features.ExplosionModule.Configuration;
using Features.ExplosionModule.Contracts;
using Features.ScreenShakeModule;
using Features.VfxModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.RopedHole {
    // The binding bomb and the black hole in one: where its explosion went off the orb opens into a hole and throws ropes
    // far out; they jerk every breakable rock onto an orbit round the hole (DiveRopeHaul), the hole grinds them
    // (DiveBlackHole) and throws out what is left of them as it closes.
    [RequireComponent(typeof(DiveBlackHole))]
    public sealed class DiveRopedHole : NetworkBehaviour {
        [Tooltip("The explosion the roped hole's projectile sets off; only this one opens it.")]
        [SerializeField] private ExplosionPreset _openingPreset;
        [SerializeField] private DiveBlackHole _hole;
        [Tooltip("The orb that throws the ropes, made on every peer.")]
        [SerializeField] private DiveBindingOrb _orbPrefab;
        [Tooltip("How far the ropes reach, metres.")]
        [SerializeField, Min(1f)] private float _ropeMeters = 40f;
        [Tooltip("How far from the centre the ropes bring the nearest and the farthest rock, metres.")]
        [SerializeField] private Vector2 _orbitMeters = new(4f, 9f);
        [Tooltip("The hole's own reach, metres (its size), and the damage its core does every tick.")]
        [SerializeField, Min(1f)] private float _holeMeters = 27f;
        [SerializeField, Min(0f)] private float _grindDamage = 100f;
        [Tooltip("The rocks are thrown out this long after the hole began to close, seconds: at its last flash.")]
        [SerializeField, Min(0f)] private float _burstDelay = 0.6f;
        [Tooltip("The ropes' flight and jerk, and the bounce of the rocks thrown out at the end.")]
        [SerializeField] private DiveBindingSlamShape _ropes = new();

        private readonly List<DiveRopeHaul> _hauls = new();
        private IExplosionService _explosions;
        private IExplosionReceiverRegistry _receivers;
        private DiveRockRegistry _rocks;
        private DiveFarRockWaker _farRocks;
        private IVfxService _vfx;
        private IScreenShakeService _screenShake;

        [Inject]
        private void InjectDependencies(IExplosionService explosions, IExplosionReceiverRegistry receivers,
            DiveRockRegistry rocks, DiveFarRockWaker farRocks, IVfxService vfx, IScreenShakeService screenShake) {
            _explosions = explosions;
            _receivers = receivers;
            _rocks = rocks;
            _farRocks = farRocks;
            _vfx = vfx;
            _screenShake = screenShake;
        }

        private DiveBlackHoleStrength Strength => new(_holeMeters, _grindDamage);

        public override void OnStartServer() =>
            _explosions.ServerExploded += OnServerExploded;

        public override void OnStopServer() {
            _explosions.ServerExploded -= OnServerExploded;
            foreach (DiveRopeHaul haul in _hauls)
                haul.LetGo();
            _hauls.Clear();
        }

        private void OnServerExploded(Vector3 center, ExplosionPreset preset, uint throwerNetId) {
            if (_openingPreset.IsSameAs(preset) == false)
                return;

            _farRocks.ServerKeepAwake(center, _ropeMeters, _ropes.Seconds + 1f);
            List<DiveAsteroidHealth> caught = new();
            DiveBindingRule.CollectInReach(_rocks.Rocks, center, _ropeMeters, caught);
            uint[] ids = new uint[caught.Count];
            for (int i = 0; i < caught.Count; i++)
                ids[i] = caught[i].netId;

            RpcThrowRopes(center, ids, Random.Range(0, int.MaxValue));
            _hole.ServerShow(center, Strength, _ropes.BlowTime);
            // Before the opening's own wave starts, so it does not throw the rocks.
            _hauls.Add(new DiveRopeHaul(center, _ropeMeters, _orbitMeters, caught, _ropes, _hole.Swirl, _receivers));
        }

        private void FixedUpdate() {
            for (int i = _hauls.Count - 1; i >= 0; i--) {
                DiveRopeHaul haul = _hauls[i];
                haul.Step(Time.fixedDeltaTime);
                if (haul.IsOver == false)
                    continue;

                _hauls.RemoveAt(i);
                haul.LetGo();
                _hole.ServerPull(haul.Center, Strength, _ropes, _burstDelay);
            }
        }

        [ClientRpc]
        private void RpcThrowRopes(Vector3 center, uint[] rockIds, int seed) =>
            DiveBindingOrb.GoOff(_orbPrefab, center, rockIds, seed, _ropes, _vfx, _screenShake);
    }
}
