namespace Features.UpgradeModule {
    // Server: the upgrades of the running scene, null outside a run.
    public sealed class CrewUpgradesBindingModel {
        public ICrewUpgrades Upgrades { get; private set; }

        public void Bind(ICrewUpgrades upgrades) =>
            Upgrades = upgrades;

        // Only the bound ones may clear: a stopping old scene must not unbind a new one.
        public void Clear(ICrewUpgrades upgrades) {
            if (Upgrades == upgrades)
                Upgrades = null;
        }
    }
}
