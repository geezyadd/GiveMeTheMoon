using Features.BehaviourTreeModule;
using Features.WatcherModule.Configuration;
using Features.WatcherModule.Core;

namespace Features.WatcherModule.Brain {
    // Dead: drops what it carries right there (the parcel drifts loose where the thief died, or falls back onto the
    // deck, and can be picked up again), plays its death on every peer while it sinks, then is removed.
    public sealed class WatcherDeathNode : BtNode {
        private readonly WatcherBrainBody _body;
        private readonly WatcherConfiguration _watcherConfiguration;
        private double _removeAt;

        public WatcherDeathNode(string name, WatcherBrainBody body, WatcherConfiguration watcherConfiguration) : base(name) {
            _body = body;
            _watcherConfiguration = watcherConfiguration;
        }

        protected override void OnStart() {
            _body.ParcelCarrier.ServerDrop();
            _body.StateSync.ServerSetActivity(WatcherActivity.Dead);
            _body.Motor.Sink(_watcherConfiguration.DeathSinkSpeed);
            _removeAt = Clock.ElapsedSeconds + _watcherConfiguration.DeathSeconds;
        }

        protected override BtStatus OnRun(float deltaTime) {
            if (Clock.ElapsedSeconds >= _removeAt)
                _body.RequestRemoval();

            return BtStatus.Running;
        }
    }
}
