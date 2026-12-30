namespace Features.UpgradeModule {
    // The server's way to the crew's upgrades (CrewUpgrades in the run's scene) for whoever sells them: the shop.
    public sealed class CrewUpgradesAccess {
        private CrewUpgrades _crew;

        public bool IsReady => _crew != null;

        public void Attach(CrewUpgrades crew) =>
            _crew = crew;

        public void Detach(CrewUpgrades crew) {
            if (_crew == crew)
                _crew = null;
        }

        public void ServerRaise(int index) =>
            _crew?.ServerRaise(index);
    }
}
