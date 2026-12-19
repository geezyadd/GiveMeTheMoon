using Features.CharacterMovableModule.Scripts;
using Features.DiveModule.Generated;
using Features.PlayerLifeModule.Scripts;
using Features.UpgradeModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule {
    // The crystals a player carries and has not sold yet, as many as the pocket holds (the crew's pocket
    // upgrade), and what the trader pays for them. They live in the per-player PlayerCrystals model, so a rejoin with
    // the same key gets them back. On the owner's peer they go to the HUD counter.
    public sealed class PlayerCrystals : PlayerCrystalsBridge {
        [SerializeField] private CharacterMovableBase _movable;

        private PlayerLifeBody _life;
        private DiveCrystalCountModel _count;
        private DiveAsteroidFieldConfiguration _configuration;
        private IUpgradeLevelsService _upgrades;

        public long Worth =>
            Bound != null ? Bound.Worth : 0;

        public int Carried =>
            Bound != null ? Bound.Count : 0;

        private int Capacity =>
            Mathf.RoundToInt(_upgrades.ValueOf(_configuration.PocketUpgrade));

        public Vector3 Position =>
            _movable.DrivenBody.Position;

        public bool IsAlive =>
            _life.Life != null && _life.LifeState == PlayerLifeState.Alive;

        [Inject]
        private void InjectDependencies(DiveCrystalCountModel count, DiveAsteroidFieldConfiguration configuration,
            IUpgradeLevelsService upgrades) {
            _count = count;
            _configuration = configuration;
            _upgrades = upgrades;
        }

        private void Awake() =>
            _life = GetComponent<PlayerLifeBody>();

        private void Update() {
            if (isLocalPlayer && Bound != null)
                _count.SetOwned(Carried, Capacity);
        }

        // How many of these crystals still fit in the pocket.
        public int CountFitting(int crystals) =>
            CrystalPocketRule.Fitting(crystals, Carried, Capacity);

        [Server]
        public void ServerAdd(int crystals, long worth) =>
            ServerSetState(new PlayerCrystalsState { Count = Carried + crystals, Worth = Worth + worth });

        // Takes this much out of the pocket, or what is left in it, and gives what was taken.
        [Server]
        public long ServerTake(long worth) {
            long taken = System.Math.Min(worth, Worth);
            if (taken > 0)
                ServerSetState(new PlayerCrystalsState {
                    Count = CrystalPocketRule.LeftAfterSale(Carried, Worth, taken),
                    Worth = Worth - taken
                });

            return taken;
        }
    }
}
