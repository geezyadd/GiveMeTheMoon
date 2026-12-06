using Features.WatcherModule.Body;

namespace Features.WatcherModule.Brain {
    // The parts of one watcher its tree commands and reads (server), and its asks to the runner.
    public sealed class WatcherBrainBody {
        public uint Id { get; }
        public WatcherMotor Motor { get; }
        public WatcherHealth Health { get; }
        public WatcherSlapReaction SlapReaction { get; }
        public WatcherParcelCarrier ParcelCarrier { get; }
        public WatcherStateSync StateSync { get; }
        public bool IsRemovalRequested { get; private set; }

        public WatcherBrainBody(uint id, WatcherMotor motor, WatcherHealth health, WatcherSlapReaction slapReaction,
                                WatcherParcelCarrier parcelCarrier, WatcherStateSync stateSync) {
            Id = id;
            Motor = motor;
            Health = health;
            SlapReaction = slapReaction;
            ParcelCarrier = parcelCarrier;
            StateSync = stateSync;
        }

        // The runner removes the watcher after the tree's tick (never from inside it).
        public void RequestRemoval() =>
            IsRemovalRequested = true;
    }
}
