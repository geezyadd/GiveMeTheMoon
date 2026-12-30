namespace Features.UpgradeModule {
    // What one player has bought, as every peer knows it.
    public interface IUpgradeLevels {
        // A run with upgrades is on; without one every upgrade is at its first level.
        public bool IsRunOn { get; }
        // Which hand weapons of the shop's list this player has bought, a bit each.
        public int HandWeaponsBought { get; }

        public int LevelOf(UpgradeDefinition upgrade);
        // What the upgrade is worth at this player's level; its first level before anything was bought.
        public float ValueOf(UpgradeDefinition upgrade);
        // False at the top level.
        public bool TryGetNext(UpgradeDefinition upgrade, out UpgradeLevel next);
    }
}
