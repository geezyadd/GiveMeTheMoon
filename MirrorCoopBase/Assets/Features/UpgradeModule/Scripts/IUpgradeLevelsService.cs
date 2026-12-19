namespace Features.UpgradeModule {
    // The crew's upgrades as every peer knows them.
    public interface IUpgradeLevelsService {
        // A run with upgrades is on; without one every upgrade is at its first level.
        public bool IsRunOn { get; }

        public int LevelOf(UpgradeDefinition upgrade);
        // What the upgrade is worth at the crew's level; its first level before anything was bought.
        public float ValueOf(UpgradeDefinition upgrade);
        // False at the top level.
        public bool TryGetNext(UpgradeDefinition upgrade, out UpgradeLevel next);
    }
}
