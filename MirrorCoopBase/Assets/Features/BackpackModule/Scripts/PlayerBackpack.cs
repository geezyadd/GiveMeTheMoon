using Features.BackpackModule.Generated;
using Mirror;
using Zenject;

namespace Features.BackpackModule {
    // The player's backpack. Its level lives in the per-player PlayerBackpack model, so a rejoin with the same key gets
    // it back; a new player starts with the first level. The shop raises it on the server.
    public sealed class PlayerBackpack : PlayerBackpackBridge {
        private BackpackCatalog _catalog;

        public IReadOnlyPlayerBackpackModel Backpack =>
            Bound;

        public int Tier =>
            Bound != null ? Bound.Tier : 0;

        // How much harder the rope pulls with this backpack than with the base one.
        public float PullMultiplier =>
            _catalog != null ? _catalog.PullMultiplierOf(Tier) : 1f;

        [Inject]
        private void InjectCatalog(BackpackCatalog catalog) =>
            _catalog = catalog;

        [Server]
        public bool ServerTryUpgradeTo(int tier) {
            if (BackpackUpgradeRule.CanUpgrade(Tier, tier, _catalog.Tiers.Count) == false)
                return false;

            ServerSetTier(tier);
            return true;
        }
    }
}
