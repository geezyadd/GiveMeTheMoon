using System.Collections.Generic;
using Features.DiveModule;
using Features.DiveModule.Death;
using Features.DiveModule.FarRocks;
using Features.ShopModule.Scripts.Core;
using Features.UpgradeModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DroneModule {
    // The crew's drones: on the server it keeps as many drill and collector drones flying as the crew's upgrades give,
    // tells how good they are at it (a drill drone's damage, how much a collector carries: upgrades of their own), and it is what the drones ask about the field: where home and the trader are, which
    // rocks a drill drone may take, where the loose crystals hang, the crew's wallet. Nobody owns a drone.
    public sealed class DroneHangar : NetworkBehaviour {
        [Header("Upgrades (crew-wide)")]
        [Tooltip("A level is one more drill drone.")]
        [SerializeField] private UpgradeDefinition _drillUpgrade;
        [Tooltip("A drill drone's damage a strike.")]
        [SerializeField] private UpgradeDefinition _drillDamageUpgrade;
        [Tooltip("A level is one more collector drone.")]
        [SerializeField] private UpgradeDefinition _collectorUpgrade;
        [Tooltip("How many crystals a collector drone carries at once.")]
        [SerializeField] private UpgradeDefinition _collectorCapacityUpgrade;
        [Header("Prefabs")]
        [SerializeField] private DiveDrone _drillPrefab;
        [SerializeField] private DiveDrone _collectorPrefab;
        [Header("Places")]
        [Tooltip("Where the drones start and hang about when idle: the platform.")]
        [SerializeField] private Transform _home;
        [Tooltip("Where the collectors sell the crystals: the trader's shop.")]
        [SerializeField] private Transform _trader;
        [SerializeField] private DiveDroppedCrystals _droppedCrystals;
        [Header("Drill drones")]
        [Tooltip("The healthiest rock a drill drone takes at each level of its damage; the last one for the levels after it.")]
        [SerializeField] private float[] _drillMaxHealthByDamageLevel = { 20f, 220f, 500f };
        [Tooltip("How far from home a drone looks for work, metres.")]
        [SerializeField, Min(1f)] private float _searchMeters = 140f;
        [Tooltip("Seconds between a drill drone's strikes.")]
        [SerializeField, Min(0.05f)] private float _drillSeconds = 0.4f;

        private readonly List<DiveDrone> _drills = new();
        private readonly List<DiveDrone> _collectors = new();
        private OwnUpgradesModel _upgrades;
        private DiveRockRegistry _rocks;
        private DiveFarRockWaker _farRocks;
        private ICrewWalletBindingModel _wallet;

        public DroneTargetClaims Claims { get; } = new();
        public DiveRockRegistry Rocks => _rocks;
        public DiveFarRockWaker FarRocks => _farRocks;
        public IReadOnlyList<DiveCrystalDrop> Drops => _droppedCrystals.Drops;
        public Vector3 Home => _home.position;
        public Vector3 Trader => _trader.position;
        public float SearchMeters => _searchMeters;
        public float DrillDamage => ValueOf(_drillDamageUpgrade);
        public float DrillSeconds => _drillSeconds;
        public float DrillMaxHealth => _drillMaxHealthByDamageLevel[
            Mathf.Min(LevelOf(_drillDamageUpgrade), _drillMaxHealthByDamageLevel.Length - 1)];
        public int CollectorCapacity => Mathf.RoundToInt(ValueOf(_collectorCapacityUpgrade));

        [Inject]
        private void InjectDependencies(OwnUpgradesModel upgrades, DiveRockRegistry rocks, ICrewWalletBindingModel wallet,
            DiveFarRockWaker farRocks) {
            _farRocks = farRocks;
            _upgrades = upgrades;
            _rocks = rocks;
            _wallet = wallet;
        }

        [Server]
        public int ServerTakeDrop(int dropId, int room, uint takerNetId, out long worth) =>
            _droppedCrystals.ServerTake(dropId, room, takerNetId, out worth);

        [Server]
        public void ServerSell(long worth) {
            if (worth > 0 && _wallet.IsBound)
                _wallet.Wallet.ServerEarn(worth);
        }

        private void Update() {
            if (isServer == false)
                return;

            Keep(_drills, _drillPrefab, LevelOf(_drillUpgrade));
            Keep(_collectors, _collectorPrefab, LevelOf(_collectorUpgrade));
        }

        private int LevelOf(UpgradeDefinition upgrade) =>
            upgrade != null && _upgrades.Levels != null ? _upgrades.Levels.LevelOf(upgrade) : 0;

        private float ValueOf(UpgradeDefinition upgrade) =>
            _upgrades.Levels != null ? _upgrades.Levels.ValueOf(upgrade) : upgrade.Levels[0].Value;

        private void Keep(List<DiveDrone> drones, DiveDrone prefab, int count) {
            drones.RemoveAll(drone => drone == null);
            while (drones.Count < count && prefab != null) {
                DiveDrone drone = Instantiate(prefab, Home + Random.insideUnitSphere * 3f + Vector3.up * 4f, Quaternion.identity);
                // Before the spawn: the brain is built in OnStartServer and asks the hangar.
                drone.GetComponent<IDroneHangarUser>().ServerSetHangar(this);
                NetworkServer.Spawn(drone.gameObject);
                drones.Add(drone);
            }

            while (drones.Count > count) {
                NetworkServer.Destroy(drones[^1].gameObject);
                drones.RemoveAt(drones.Count - 1);
            }
        }
    }
}
