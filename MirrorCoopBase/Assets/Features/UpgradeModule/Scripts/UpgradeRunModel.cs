namespace Features.UpgradeModule {
    // Whether a run with upgrades is on (on every peer) and which one it is: a record of another run starts over.
    public sealed class UpgradeRunModel {
        public bool IsOn { get; private set; }
        // Counts up with every run of this peer; only the server's number matters. The first run is 1.
        public int Run { get; private set; }

        public void Begin() {
            IsOn = true;
            Run++;
        }

        public void End() =>
            IsOn = false;
    }
}
