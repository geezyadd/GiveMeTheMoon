using Features.DirectorModule.Contracts;

namespace Features.WatcherModule.Server {
    // The thieves' card while any watcher of the swarm is around; cancelling calls them off (they fly away).
    public sealed class WatcherThreatRun : IThreatRun {
        private readonly WatcherSwarmModel _watcherSwarmModel;
        private bool _isCancelled;

        public bool IsFinished => _watcherSwarmModel.Count == 0;
        public ThreatOutcome Outcome => IsFinished == false ? ThreatOutcome.Running : _isCancelled ? ThreatOutcome.Cancelled : ThreatOutcome.Done;

        public WatcherThreatRun(WatcherSwarmModel watcherSwarmModel) =>
            _watcherSwarmModel = watcherSwarmModel;

        public void Cancel() {
            if (IsFinished)
                return;

            _isCancelled = true;
            _watcherSwarmModel.Recall();
        }
    }
}
