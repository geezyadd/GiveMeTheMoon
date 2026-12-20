using Features.NetworkModelModule.Scripts;

namespace Features.UpgradeModule {
    // The upgrades of a player by the stable key, for whoever has no player object at hand.
    public interface IUpgradeLevelsService {
        public IUpgradeLevels Of(PlayerKey player);
    }
}
