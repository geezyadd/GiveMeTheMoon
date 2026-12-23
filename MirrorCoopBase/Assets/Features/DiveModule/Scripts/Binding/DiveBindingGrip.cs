using System.Collections.Generic;
using Features.ExplosionModule;
using Features.ExplosionModule.Configuration;
using Features.ExplosionModule.Contracts;
using Features.DiveModule.Leading;
using Features.ScreenShakeModule;
using Features.UpgradeModule;
using Features.VfxModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Binding {
    // The binding bomb's grip on the rocks: when its pulling wave goes off (an explosion preset that pulls in), the orb
    // stays there on every peer and throws ropes to every breakable rock around, and the server slams those rocks
    // together (DiveBindingSlam); how far it reaches and how hard they strike are the thrower's upgrades. With no rock around the ropes fly out into the empty and are sucked back.
    public sealed class DiveBindingGrip : NetworkBehaviour {
        [Tooltip("The explosion the binding bomb sets off; only this one grips.")]
        [SerializeField] private ExplosionPreset _bindingPreset;
        [Tooltip("The orb that stays and throws the ropes, made on every peer.")]
        [SerializeField] private DiveBindingOrb _orbPrefab;
        [Tooltip("How far the ropes reach, metres. The wave that drags items and crewmates keeps the explosion's own radius.")]
        [SerializeField] private UpgradeDefinition _radiusUpgrade;
        [Tooltip("The damage each gripped rock takes when they slam together.")]
        [SerializeField] private UpgradeDefinition _damageUpgrade;
        [SerializeField] private DiveBindingSlamShape _slam = new();

        private readonly List<DiveBindingSlam> _slams = new();
        private IExplosionService _explosions;
        private IExplosionReceiverRegistry _receivers;
        private DiveRockRegistry _rocks;
        private FarRocks.DiveFarRockWaker _farRocks;
        private IVfxService _vfx;
        private IScreenShakeService _screenShake;

        [Inject]
        private void InjectDependencies(IExplosionService explosions, IExplosionReceiverRegistry receivers,
            DiveRockRegistry rocks, FarRocks.DiveFarRockWaker farRocks, IVfxService vfx, IScreenShakeService screenShake) {
            _explosions = explosions;
            _receivers = receivers;
            _rocks = rocks;
            _farRocks = farRocks;
            _vfx = vfx;
            _screenShake = screenShake;
        }

        public override void OnStartServer() =>
            _explosions.ServerExploded += OnServerExploded;

        public override void OnStopServer() {
            _explosions.ServerExploded -= OnServerExploded;
            foreach (DiveBindingSlam slam in _slams)
                slam.LetGo();
            _slams.Clear();
        }

        private void OnServerExploded(Vector3 center, ExplosionPreset preset, uint throwerNetId) {
            if (preset != _bindingPreset)
                return;

            float reach = DiveThrowerUpgrades.ValueOf(_radiusUpgrade, throwerNetId);
            _farRocks.ServerKeepAwake(center, reach, _slam.Seconds + 1f);
            List<DiveAsteroidHealth> gripped = new();
            DiveBindingRule.CollectInReach(_rocks.Rocks, center, reach, gripped);
            uint[] ids = new uint[gripped.Count];
            for (int i = 0; i < gripped.Count; i++)
                ids[i] = gripped[i].netId;

            RpcThrowRopes(center, ids, Random.Range(0, int.MaxValue));
            // Before the bomb's own wave starts, so it does not throw the rocks.
            if (gripped.Count > 0)
                _slams.Add(new DiveBindingSlam(center, gripped, _slam,
                    DiveThrowerUpgrades.ValueOf(_damageUpgrade, throwerNetId), _receivers));
        }

        private void FixedUpdate() {
            for (int i = _slams.Count - 1; i >= 0; i--) {
                _slams[i].Step(Time.fixedDeltaTime);
                if (_slams[i].IsOver == false)
                    continue;

                _slams[i].LetGo();
                _slams.RemoveAt(i);
            }
        }

        [ClientRpc]
        private void RpcThrowRopes(Vector3 center, uint[] rockIds, int seed) {
            List<Transform> rocks = new();
            for (int i = 0; i < rockIds.Length; i++)
                if (NetworkClient.spawned.TryGetValue(rockIds[i], out NetworkIdentity rock))
                    rocks.Add(rock.transform);

            DiveBindingOrb orb = Instantiate(_orbPrefab, center, Quaternion.identity);
            if (rockIds.Length > 0)
                orb.Grip(rocks.ToArray(), _slam, _vfx, _screenShake);
            else
                orb.Miss(seed);
        }
    }
}
